<?php

use App\Models\Attendance;
use App\Models\Device;
use App\Models\Student;
use Illuminate\Support\Facades\Route;

Route::get('/', function () {
    return view('welcome', [
        'totalSiswa' => Student::count(),
        'absenHariIni' => Attendance::whereDate('date', now()->toDateString())->count(),
        'totalPerangkat' => Device::where('is_active', true)->count(),
    ]);
});
