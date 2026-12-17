<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;

class AdminAnimalController extends Controller
{
    // 動物一覧
    public function index(Request $request)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $keyword = $request->input('keyword');

        $animals = DB::table('animals')
            ->select('id', 'name', 'created_at')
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

        return view('admin.animals.index', compact(
            'animals',
            'keyword'
        ));
    }

    // 動物詳細
    public function show($id)
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        $animal = DB::table('animals')
            ->select('id', 'name', 'created_at', 'updated_at')
            ->where('id', $id)
            ->first();

        if (!$animal) {
            abort(404);
        }

        return view('admin.animals.show', compact('animal'));
    }
}
