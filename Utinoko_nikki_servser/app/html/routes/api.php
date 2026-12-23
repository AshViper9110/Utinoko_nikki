<?php

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Route;
use App\Http\Controllers;

Route::get('/user', function (Request $request) {
    return $request->user();
})->middleware('auth:sanctum');

Route::get('/items', [Controllers\ItemController::class, 'index']);

Route::get('/elder-user', [Controllers\ElderUserController::class, 'index']);
Route::post('/elder-user', [Controllers\ElderUserController::class, 'store']);
Route::post('/elder-user/{id}/link-code', [Controllers\ElderUserController::class, 'issueLinkCode']);
Route::delete('/elder-user/{id}/link-code', [Controllers\ElderUserController::class, 'deleteLinkCode']);
Route::put('/elderUser/{id}', [Controllers\ElderUserController::class, 'update']);
Route::delete('/elderUser/{id}', [Controllers\ElderUserController::class, 'destroy']);

Route::get('/family-user', [Controllers\FamilyUserController::class, 'index']);
Route::post('/family-user', [Controllers\FamilyUserController::class, 'store']);
Route::put('/familyUser/{id}', [Controllers\FamilyUserController::class, 'update']);
Route::delete('/familyUser/{id}', [Controllers\FamilyUserController::class, 'destroy']);

Route::get('/family-link', [Controllers\FamilyLinkController::class, 'index']);
Route::post('/family-link', [Controllers\FamilyLinkController::class, 'store']);
Route::post('/family-link/join', [Controllers\FamilyLinkController::class, 'join'])->middleware('throttle:5,1');
Route::post('/family-link/{id}/approve', [Controllers\FamilyLinkController::class, 'approve']);
Route::post('/family-link/{id}/reject', [Controllers\FamilyLinkController::class, 'reject']);
Route::put('/familyLink/{id}', [Controllers\FamilyLinkController::class, 'update']);
Route::delete('/familyLink/{id}', [Controllers\FamilyLinkController::class, 'destroy']);

Route::get('/games', [Controllers\GameController::class, 'index']);
Route::post('/games', [Controllers\GameController::class, 'store']);
Route::get('/play-log', [Controllers\PlayLogController::class, 'index']);
Route::post('/play-log', [Controllers\PlayLogController::class, 'store']);
Route::get('/videos', [Controllers\VideoController::class, 'index']);
Route::post('/videos', [Controllers\VideoController::class, 'store']);
Route::get('/user-item', [Controllers\UserItemsController::class, 'index']);
Route::post('/user-item', [Controllers\UserItemsController::class, 'store']);

Route::get('/animals', [Controllers\AnimalsController::class, 'index']);
Route::post('/animals', [Controllers\AnimalsController::class, 'store']);
Route::put('/animals/{id}', [Controllers\AnimalsController::class, 'update']);
Route::delete('/animals/{id}', [Controllers\AnimalsController::class, 'destroy']);

Route::get('/user-pets', [Controllers\UserPetContoroller::class, 'index']);
Route::post('/user-pets', [Controllers\UserPetContoroller::class, 'store']);
Route::put('/user-pets/{id}', [Controllers\UserPetContoroller::class, 'update']);
Route::delete('/user-pets/{id}', [Controllers\UserPetContoroller::class, 'destroy']);

Route::get('/watch-logs', [Controllers\WatchLogContoroller::class, 'index']);
Route::post('/watch-logs', [Controllers\WatchLogContoroller::class, 'store']);

// 認証コード発行
Route::post('/elder-link-codes', [Controllers\ElderLinkCodeController::class, 'store']);
// 認証コード確認・家族ユーザー連携
Route::post('/elder-link-codes/verify', [Controllers\ElderLinkCodeController::class, 'verify']);

// 高齢者側：承認待ち一覧
Route::get('/family-link-requests', [Controllers\ElderLinkCodeController::class, 'index']);

// 高齢者側：承認
Route::post('/family-link-requests/{id}/approve', [Controllers\ElderLinkCodeController::class, 'approve']);

// 高齢者側：拒否
Route::post('/family-link-requests/{id}/reject', [Controllers\ElderLinkCodeController::class, 'reject']);

// 家族側：申請状況確認
Route::get('/family-link-requests/{id}/status', [Controllers\ElderLinkCodeController::class, 'status']);
