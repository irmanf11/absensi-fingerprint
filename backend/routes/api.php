<?php

use App\Http\Controllers\Api\AttendanceApiController;
use App\Http\Controllers\Api\StudentApiController;
use Illuminate\Support\Facades\Route;

// Semua route ini butuh header: Authorization: Bearer <token-device>
Route::middleware('auth:sanctum')->group(function () {
    Route::get('/students', [StudentApiController::class, 'index']);
    Route::get('/students/with-fingerprints', [StudentApiController::class, 'withFingerprints']);
    Route::post('/students/{student}/fingerprint', [StudentApiController::class, 'storeFingerprint']);

    Route::post('/attendance', [AttendanceApiController::class, 'store']);
});
