<?php

use Illuminate\Support\Facades\Route;
use App\Http\Controllers\AdminAuthController;
use App\Http\Controllers\AdminElderUserController;
use App\Http\Controllers\AdminFamilyUserController;
use App\Http\Controllers\AdminItemController;
use App\Http\Controllers\AdminVideoController;
use App\Http\Controllers\AdminGameController;
use App\Http\Controllers\AdminAnimalController;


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

//　家族ユーザー管理
Route::get('/admin/family-users', [AdminFamilyUserController::class, 'index'])
    ->name('admin.family-users.index');

//　家族ユーザー詳細
Route::get('/admin/family-users/{id}', [AdminFamilyUserController::class, 'show'])
    ->name('admin.family-users.show');

//　アイテム一覧
Route::get('/admin/items', [AdminItemController::class, 'index'])
    ->name('admin.items.index');

//　アイテム詳細
Route::get('/admin/items/{id}', [AdminItemController::class, 'show'])
    ->name('admin.items.show');

//　動画一覧
Route::get('/admin/videos', [AdminVideoController::class, 'index'])
    ->name('admin.videos.index');

//  動画詳細
Route::get('/admin/videos/{id}', [AdminVideoController::class, 'show'])
    ->name('admin.videos.show');

// ゲーム一覧
Route::get('/admin/games', [AdminGameController::class, 'index'])
    ->name('admin.games.index');

//　ゲーム詳細
Route::get('/admin/games/{id}', [AdminGameController::class, 'show'])
    ->name('admin.games.show');

// 動物一覧
Route::get('/admin/animals', [AdminAnimalController::class, 'index'])
    ->name('admin.animals.index');

// 動物詳細
Route::get('/admin/animals/{id}', [AdminAnimalController::class, 'show'])
    ->name('admin.animals.show');
