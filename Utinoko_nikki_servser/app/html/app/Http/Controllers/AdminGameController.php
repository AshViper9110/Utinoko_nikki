<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;

class AdminGameController extends Controller
{
    // ゲーム一覧
    public function index(Request $request)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $keyword = $request->input('keyword');

        $games = DB::table('games')
            ->select('id', 'name', 'type', 'created_at')
            ->when($keyword !== null && $keyword !== '', function ($query) use ($keyword) {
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

        return view('admin.games.index', compact(
            'games',
            'keyword'
        ));
    }

    // ゲーム詳細
    public function show($id)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $game = DB::table('games')
            ->select('id', 'name', 'type', 'created_at', 'updated_at')
            ->where('id', $id)
            ->first();

        if (!$game) {
            abort(404);
        }

        return view('admin.games.show', compact('game'));
    }
}
