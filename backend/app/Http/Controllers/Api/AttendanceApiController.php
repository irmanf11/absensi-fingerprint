<?php

namespace App\Http\Controllers\Api;

use App\Http\Controllers\Controller;
use App\Models\Attendance;
use App\Models\Student;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Validator;

class AttendanceApiController extends Controller
{
    /**
     * POST /api/attendance
     * body: { "student_id": 123 }
     *
     * Tanggal & jam TIDAK dikirim dari client — selalu diambil dari waktu
     * server saat request ini diterima (menghindari manipulasi jam PC client).
     * Dipanggil client segera setelah verifikasi 1:N sukses.
     */
    public function store(Request $request)
    {
        $validator = Validator::make($request->all(), [
            'student_id' => 'required|integer|exists:students,id',
        ]);

        if ($validator->fails()) {
            return response()->json(['message' => $validator->errors()->first()], 422);
        }

        $student = Student::findOrFail($request->integer('student_id'));
        $device = $request->user(); // instance Device, dari token Sanctum

        $now = now();

        $existing = Attendance::where('student_id', $student->id)
            ->where('date', $now->toDateString())
            ->first();

        if ($existing) {
            return response()->json([
                'message' => 'Siswa sudah tercatat hadir hari ini.',
                'already_recorded' => true,
                'name' => $student->name,
                'class' => $student->class,
                'time' => $existing->time,
            ], 409);
        }

        $attendance = Attendance::create([
            'student_id' => $student->id,
            'device_id' => $device?->id,
            'date' => $now->toDateString(),
            'time' => $now->toTimeString(),
        ]);

        if ($device) {
            $device->update(['last_seen_at' => $now]);
        }

        return response()->json([
            'message' => 'Absensi berhasil dicatat.',
            'name' => $student->name,
            'class' => $student->class,
            'date' => $attendance->date->toDateString(),
            'time' => $attendance->time,
        ], 201);
    }
}
