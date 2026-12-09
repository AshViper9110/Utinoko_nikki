<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;

class AdminElderUserController extends Controller
{
    // 高齢者ユーザー一覧
    public function index(Request $request)
    {
        // 管理者ログイン確認
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $keyword = $request->input('keyword');

        // 高齢者ユーザー取得
        $elderUsers = DB::table('elder_users')
            ->select('id', 'name', 'firebase_uid')
            ->when($keyword, function ($query, $keyword) {
                $query->where(function ($q) use ($keyword) {
                    $q->where('name', 'like', "%{$keyword}%")
                        ->orWhere('firebase_uid', 'like', "%{$keyword}%");

                    if (is_numeric($keyword)) {
                        $q->orWhere('id', $keyword);
                    }
                });
            })
            ->orderBy('id', 'desc')
            ->paginate(10)
            ->withQueryString();

        return view('admin.elder-users.index', compact(
            'elderUsers',
            'keyword'
        ));
    }

    // 高齢者ユーザー詳細
    public function show($id)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        // 高齢者ユーザー情報
        $elderUser = DB::table('elder_users')
            ->select('id', 'name', 'firebase_uid')
            ->where('id', $id)
            ->first();

        if (!$elderUser) {
            abort(404);
        }

        // 紐付いている家族ユーザー情報と関係性
        $familyLinks = DB::table('family_links')
            ->join(
                'family_users',
                'family_links.family_user_id',
                '=',
                'family_users.id'
            )
            ->select(
                'family_users.id',
                'family_users.name',
                'family_users.firebase_uid',
                'family_links.relationship'
            )
            ->where('family_links.elder_user_id', $id)
            ->orderBy('family_users.id')
            ->get();

        return view('admin.elder-users.show', compact(
            'elderUser',
            'familyLinks'
        ));
    }
}
