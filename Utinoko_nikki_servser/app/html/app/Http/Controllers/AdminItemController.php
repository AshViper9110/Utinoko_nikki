<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;

class AdminItemController extends Controller
{
    // アイテム一覧
    public function index(Request $request)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $keyword = $request->input('keyword');

        $items = DB::table('items')
            ->select('id', 'name', 'type')
            ->when($keyword !== null && $keyword !== '', function ($query) use ($keyword) {
                $query->where(function ($q) use ($keyword) {
                    $q->where('name', 'like', "%{$keyword}%");

                    if (is_numeric($keyword)) {
                        $q->orWhere('id', $keyword)
                            ->orWhere('type', $keyword);
                    }
                });
            })
            ->orderBy('id', 'desc')
            ->paginate(10)
            ->withQueryString();

        return view('admin.items.index', compact(
            'items',
            'keyword'
        ));
    }

    // アイテム詳細
    public function show($id)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $item = DB::table('items')
            ->select('id', 'name', 'type')
            ->where('id', $id)
            ->first();

        if (!$item) {
            abort(404);
        }

        return view('admin.items.show', compact('item'));
    }
}
