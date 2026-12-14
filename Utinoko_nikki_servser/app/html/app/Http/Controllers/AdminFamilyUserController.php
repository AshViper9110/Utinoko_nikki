<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;

class AdminFamilyUserController extends Controller
{
    // 家族ユーザー一覧
    public function index(Request $request)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $keyword = $request->input('keyword');

        $familyUsers = DB::table('family_users')
            ->select('id', 'name', 'firebase_uid')
            ->when($keyword, function ($query, $keyword) {
                $query->where(function ($q) use ($keyword) {
                    $q->where('name', 'like', "%{$keyword}%");

                    if (is_numeric($keyword)) {
                        $q->orWhere('id', $keyword);
                    }
                });
            })
            ->orderBy('id', 'desc')
            ->paginate(10)
            ->withQueryString();

        return view('admin.family-users.index', compact(
            'familyUsers',
            'keyword'
        ));
    }

    // 家族ユーザー詳細
    public function show($id)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $familyUser = DB::table('family_users')
            ->select('id', 'name', 'firebase_uid')
            ->where('id', $id)
            ->first();

        if (!$familyUser) {
            abort(404);
        }

        // 紐付いている高齢者ユーザーと関係性
        $elderLinks = DB::table('family_links')
            ->join(
                'elder_users',
                'family_links.elder_user_id',
                '=',
                'elder_users.id'
            )
            ->select(
                'elder_users.id',
                'elder_users.name',
                'family_links.relationship'
            )
            ->where('family_links.family_user_id', $id)
            ->orderBy('elder_users.id')
            ->get();

        return view('admin.family-users.show', compact(
            'familyUser',
            'elderLinks'
        ));
    }
}
