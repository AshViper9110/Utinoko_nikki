<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\DB;

class ElderUserController extends Controller
{
    // 高齢者ユーザー取得
    public function index(Request $request): JsonResponse
    {
        $id = $request->query('id');

        if ($id !== null && $id !== '') {
            $user = DB::table('elder_users')
                ->select('id', 'name', 'firebase_uid')
                ->where('id', $id)
                ->first();

            return response()->json($user);
        }

        $user = DB::table('elder_users')
            ->select('id', 'name', 'firebase_uid')
            ->get();

        return response()->json($user);
    }

    private function newLinkCode(): string
    {
        do {
            $code = (string) random_int(100000, 999999);
        } while (DB::table('elder_users')->where('link_code', $code)->exists());
        return $code;
    }

    // 連携コードの再発行(10分有効)
    public function issueLinkCode(int $id): JsonResponse
    {
        if (!DB::table('elder_users')->where('id', $id)->exists()) {
            return response()->json(['message' => '高齢者ユーザーが存在しません'], 404);
        }
        $code = $this->newLinkCode();
        DB::table('elder_users')->where('id', $id)->update([
            'link_code' => $code,
            'link_code_expires_at' => now()->addMinutes(30),
            'updated_at' => now(),
        ]);
        return response()->json(['link_code' => $code, 'expires_in' => 1800]);
    }

    // 連携コードの削除
    public function deleteLinkCode(int $id): JsonResponse
    {
        DB::table('elder_users')->where('id', $id)->update([
            'link_code' => null,
            'link_code_expires_at' => null,
            'updated_at' => now(),
        ]);
        return response()->json(['message' => '認証コードを削除しました']);
    }

    // 高齢者ユーザー登録
    public function store(Request $request): JsonResponse
    {
        // バリデーション
        $validated = $request->validate([
            'name' => 'required|string|max:255',
            'firebase_uid' => 'required|string|max:128|unique:elder_users,firebase_uid',
        ]);

        $linkCode = $this->newLinkCode();

        // データ登録
        $id = DB::table('elder_users')->insertGetId([
            'name' => $validated['name'],
            'firebase_uid' => $validated['firebase_uid'],
            'link_code' => $linkCode,
            'link_code_expires_at' => now()->addMinutes(30),
            'created_at' => now(),
            'updated_at' => now(),
        ]);

        // 登録したユーザーを取得
        $user = DB::table('elder_users')
            ->select('id', 'name', 'firebase_uid', 'link_code')
            ->where('id', $id)
            ->first();

        return response()->json($user, 201);
    }

    //編集
    public function update(Request $request, int $id): JsonResponse
    {
        // 対象のユーザーが存在するか確認
        $user = DB::table('elder_users')
            ->where('id', $id)
            ->first();

        if (!$user) {
            return response()->json([
                'message' => '指定されたユーザーが存在しません。'
            ], 404);
        }

        // バリデーション
        $validated = $request->validate([
            'name' => 'required|string|max:100',
        ]);

        try {
            // ユーザー情報を更新
            DB::table('elder_users')
                ->where('id', $id)
                ->update([
                    'name' => $validated['name'],
                    'updated_at' => now(),
                ]);

            // 更新後のユーザー情報を取得
            $user = DB::table('elder_users')
                ->select('id', 'name', 'firebase_uid')
                ->where('id', $id)
                ->first();

            return response()->json($user, 200);

        } catch (\Illuminate\Database\QueryException $e) {
            return response()->json([
                'message' => 'ユーザー情報の更新中にデータベースエラーが発生しました。'
            ], 500);
        }
    }

    //削除
    public function destroy(int $id): JsonResponse
    {
        // 対象のユーザーが存在するか確認
        $user = DB::table('elder_users')
            ->where('id', $id)
            ->first();

        if (!$user) {
            return response()->json([
                'message' => '指定されたユーザーが存在しません。'
            ], 404);
        }

        try {
            // ユーザーを削除
            DB::table('elder_users')
                ->where('id', $id)
                ->delete();

            return response()->json([
                'message' => 'ユーザーを削除しました。'
            ], 200);

        } catch (\Illuminate\Database\QueryException $e) {

            // 外部キー制約違反
            if (($e->errorInfo[1] ?? null) === 1451) {
                return response()->json([
                    'message' => 'このユーザーは他のデータから参照されているため削除できません。'
                ], 409);
            }

            // その他のデータベースエラー
            return response()->json([
                'message' => 'データベースエラーが発生しました。'
            ], 500);
        }
    }
}
