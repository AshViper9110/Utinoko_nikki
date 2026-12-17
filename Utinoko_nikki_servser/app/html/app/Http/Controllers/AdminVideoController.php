<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;

class AdminVideoController extends Controller
{
    // 動画一覧
    public function index(Request $request)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $keyword = $request->input('keyword');

        $videos = DB::table('videos')
            ->select('id', 'name', 'url', 'created_at')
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

        return view('admin.videos.index', compact(
            'videos',
            'keyword'
        ));
    }

    // 動画詳細
    public function show($id)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $video = DB::table('videos')
            ->select('id', 'name', 'url', 'created_at', 'updated_at')
            ->where('id', $id)
            ->first();

        if (!$video) {
            abort(404);
        }

        return view('admin.videos.show', compact('video'));
    }
}
