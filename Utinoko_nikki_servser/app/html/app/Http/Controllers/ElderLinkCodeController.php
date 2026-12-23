<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Carbon;

class ElderLinkCodeController extends Controller
{
    // 認証コード発行
    public function store(Request $request): JsonResponse
    {
        // バリデーション
        $validated = $request->validate([
            'elder_id' => 'required|integer|exists:elder_users,id',
        ]);

        $elderId = $validated['elder_id'];

        // 認証コードの発行・保存
        $result = DB::transaction(function () use ($elderId) {

            // 同じ高齢者の既存コードを削除
            DB::table('elder_link_codes')
                ->where('elder_id', $elderId)
                ->delete();

            // 8桁の認証コードを生成
            do {
                $linkCode = (string) random_int(10000000, 99999999);

                $exists = DB::table('elder_link_codes')
                    ->where('link_code', $linkCode)
                    ->exists();

            } while ($exists);

            // 有効期限を30分後に設定
            $expiresAt = now()->addMinutes(30);

            // データ登録
            DB::table('elder_link_codes')->insert([
                'elder_id' => $elderId,
                'created_at' => now(),
                'link_code' => $linkCode,
                'link_code_expires_at' => $expiresAt,
            ]);

            return [
                'elder_id' => $elderId,
                'link_code' => $linkCode,
                'link_code_expires_at' => $expiresAt->toDateTimeString(),
            ];
        });

        return response()->json([
            'message' => '認証コードを発行しました。',
            'data' => $result,
        ], 201);
    }

    // 認証コード確認・連携申請
    public function verify(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'link_code' => 'required|string|size:8',
            'family_user_id' => 'required|integer|exists:family_users,id',
            'relationship' => 'required|string|max:50',
        ]);

        $result = DB::transaction(function () use ($validated) {

            $linkCode = DB::table('elder_link_codes')
                ->where('link_code', $validated['link_code'])
                ->lockForUpdate()
                ->first();

            if (!$linkCode) {
                return 'invalid';
            }

            // 有効期限確認
            if (now()->greaterThan($linkCode->link_code_expires_at)) {
                DB::table('elder_link_codes')
                    ->where('id', $linkCode->id)
                    ->delete();

                return 'expired';
            }

            // 未使用コードか確認
            if ($linkCode->status !== 'unused') {
                return 'used';
            }

            // 連携済みか確認
            $exists = DB::table('family_links')
                ->where('elder_user_id', $linkCode->elder_id)
                ->where('family_user_id', $validated['family_user_id'])
                ->exists();

            if ($exists) {
                return 'already_linked';
            }

            // 承認待ちに変更
            DB::table('elder_link_codes')
                ->where('id', $linkCode->id)
                ->update([
                    'family_user_id' => $validated['family_user_id'],
                    'relationship' => $validated['relationship'],
                    'status' => 'pending',
                    'updated_at' => now(),
                ]);

            return 'success';
        });

        if ($result !== 'success') {
            $messages = [
                'invalid' => ['認証コードが正しくありません。', 404],
                'expired' => ['認証コードの有効期限が切れています。', 400],
                'used' => ['この認証コードは使用済みです。', 409],
                'already_linked' => ['すでに連携されています。', 409],
            ];

            return response()->json([
                'message' => $messages[$result][0],
            ], $messages[$result][1]);
        }

        return response()->json([
            'message' => '連携申請を送信しました。高齢者ユーザーの承認をお待ちください。',
        ], 200);
    }

    // 高齢者側：承認待ち一覧
    public function index(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'elder_id' => 'required|integer|exists:elder_users,id',
        ]);

        // 有効期限切れの申請を削除
        DB::table('elder_link_codes')
            ->where('elder_id', $validated['elder_id'])
            ->where('status', 'pending')
            ->where('link_code_expires_at', '<=', now())
            ->delete();

        // 承認待ちを取得
        $requests = DB::table('elder_link_codes')
            ->where('elder_id', $validated['elder_id'])
            ->where('status', 'pending')
            ->where('link_code_expires_at', '>', now())
            ->select(
                'id',
                'family_user_id',
                'relationship',
                'created_at'
            )
            ->orderBy('created_at', 'desc')
            ->get();

        return response()->json([
            'data' => $requests,
        ]);
    }

    // 高齢者側：連携を承認
    public function approve(Request $request, int $id): JsonResponse
    {
        $validated = $request->validate([
            'elder_id' => 'required|integer|exists:elder_users,id',
        ]);

        $result = DB::transaction(function () use ($validated, $id) {

            $linkCode = DB::table('elder_link_codes')
                ->where('id', $id)
                ->where('elder_id', $validated['elder_id'])
                ->lockForUpdate()
                ->first();

            if (!$linkCode || $linkCode->status !== 'pending') {
                return 'invalid';
            }

            if (now()->greaterThanOrEqualTo($linkCode->link_code_expires_at)) {
                DB::table('elder_link_codes')
                    ->where('id', $id)
                    ->delete();

                return 'expired';
            }

            // family_linksに登録
            DB::table('family_links')->insert([
                'elder_user_id' => $linkCode->elder_id,
                'family_user_id' => $linkCode->family_user_id,
                'relationship' => $linkCode->relationship,
                'created_at' => now(),
                'updated_at' => now(),
            ]);

            // 承認済みに変更
            DB::table('elder_link_codes')
                ->where('id', $id)
                ->update([
                    'status' => 'approved',
                    'updated_at' => now(),
                ]);

            return 'success';
        });

        if ($result !== 'success') {
            return response()->json([
                'message' => $result === 'expired'
                    ? '申請の有効期限が切れています。'
                    : '申請が見つからないか、処理済みです。',
            ], $result === 'expired' ? 400 : 404);
        }

        return response()->json([
            'message' => '家族ユーザーとの連携を承認しました。',
        ]);
    }

    // 高齢者側：連携を拒否
    public function reject(Request $request, int $id): JsonResponse
    {
        $validated = $request->validate([
            'elder_id' => 'required|integer|exists:elder_users,id',
        ]);

        $result = DB::table('elder_link_codes')
            ->where('id', $id)
            ->where('elder_id', $validated['elder_id'])
            ->where('status', 'pending')
            ->where('link_code_expires_at', '>', now())
            ->update([
                'status' => 'rejected',
                'updated_at' => now(),
            ]);

        if ($result === 0) {
            return response()->json([
                'message' => '申請が見つからないか、期限切れです。',
            ], 404);
        }

        return response()->json([
            'message' => '連携申請を拒否しました。',
        ]);
    }

    // 家族側：申請状況を確認
    public function status(Request $request, int $id): JsonResponse
    {
        $validated = $request->validate([
            'family_user_id' => 'required|integer|exists:family_users,id',
        ]);

        $requestData = DB::table('elder_link_codes')
            ->where('id', $id)
            ->where('family_user_id', $validated['family_user_id'])
            ->select('status')
            ->first();

        if (!$requestData) {
            return response()->json([
                'message' => '申請が見つかりません。',
            ], 404);
        }

        return response()->json([
            'status' => $requestData->status,
        ]);
    }
}
