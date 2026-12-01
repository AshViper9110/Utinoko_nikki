<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Hash;

class AdminAuthController extends Controller
{
    // ログイン画面
    public function showLogin()
    {
        if (session()->has('admin_user_id')) {
            return redirect()->route('admin.dashboard');
        }

        return view('admin.auth.login');
    }

    // ログイン処理
    public function login(Request $request)
    {
        $request->validate([
            'name' => ['required'],
            'password' => ['required'],
        ]);

        $admin = DB::table('admin_users')
            ->where('name', $request->name)
            ->first();

        if (!$admin || !Hash::check($request->password, $admin->password)) {
            return back()
                ->withErrors(['login' => 'ユーザー名またはパスワードが違います。'])
                ->withInput($request->only('name'));
        }

        $request->session()->regenerate();

        session([
            'admin_user_id' => $admin->id,
            'admin_user_name' => $admin->name,
        ]);

        return redirect()->route('admin.dashboard');
    }

    // 管理トップ画面
    public function dashboard()
    {
        if (!session()->has('admin_user_id')) {
            return redirect()->route('admin.login');
        }

        return view('admin.dashboard.index');
    }

    // ログアウト
    public function logout(Request $request)
    {
        $request->session()->forget([
            'admin_user_id',
            'admin_user_name',
        ]);

        $request->session()->invalidate();
        $request->session()->regenerateToken();

        return redirect()->route('admin.login');
    }
}
