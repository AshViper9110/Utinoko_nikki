<?php

use Illuminate\Support\Facades\Route;
use App\Http\Controllers\AdminAuthController;
use App\Http\Controllers\AdminElderUserController;

// ログイン画面
Route::get('/admin/login', [AdminAuthController::class, 'showLogin'])
    ->name('admin.login');

// ログイン処理
Route::post('/admin/login', [AdminAuthController::class, 'login'])
    ->name('admin.login.post');

// 管理画面
Route::get('/admin', [AdminAuthController::class, 'dashboard'])
    ->name('admin.dashboard');

// ログアウト
Route::post('/admin/logout', [AdminAuthController::class, 'logout'])
    ->name('admin.logout');

// 高齢者ユーザー管理
Route::get('/admin/elder-users', [AdminElderUserController::class, 'index'])
    ->name('admin.elder-users.index');

// 高齢者ユーザー詳細
Route::get('/admin/elder-users/{id}', [AdminElderUserController::class, 'show'])
    ->name('admin.elder-users.show');
