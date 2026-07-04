<?php

namespace App\Http\Controllers\Api;

use App\Http\Controllers\Controller;
use App\Models\Student;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Validator;

class StudentApiController extends Controller
{
    /**
     * GET /api/students
     * Dipakai Form_Enroll untuk menampilkan daftar siswa + status fingerprint.
     */
    public function index()
    {
        $students = Student::query()
            ->orderBy('name')
            ->get()
            ->map(fn (Student $s) => [
                'id' => $s->id,
                'nis' => $s->nis,
                'full_name' => $s->name,
                'team' => $s->class, // dipakai sebagai "kelas" di client (nama field disamakan biar reuse kode lama)
                'gender' => $s->gender,
                'has_fingerprint' => $s->has_fingerprint_1,
                'has_fingerprint_2' => $s->has_fingerprint_2,
            ]);

        return response()->json($students);
    }

    /**
     * GET /api/students/with-fingerprints
     * Dipakai Form_Verify untuk memuat semua template FMD sebagai kandidat identifikasi 1:N.
     */
    public function withFingerprints()
    {
        $students = Student::query()
            ->where(function ($q) {
                $q->whereNotNull('fingerprint_template_1')
                  ->orWhereNotNull('fingerprint_template_2');
            })
            ->get([
                'id', 'nis', 'name', 'class',
                'fingerprint_template_1', 'fingerprint_template_2',
            ])
            ->map(fn (Student $s) => [
                'id' => $s->id,
                'full_name' => $s->name,
                'team' => $s->class,
                'fingerprint_template' => $s->fingerprint_template_1,
                'fingerprint_template_2' => $s->fingerprint_template_2,
            ]);

        return response()->json($students);
    }

    /**
     * POST /api/students/{student}/fingerprint
     * body: { "slot": 1|2, "template": "<xml FMD dari SDK>" }
     */
    public function storeFingerprint(Request $request, Student $student)
    {
        $validator = Validator::make($request->all(), [
            'slot' => 'required|integer|in:1,2',
            'template' => 'required|string',
        ]);

        if ($validator->fails()) {
            return response()->json(['message' => $validator->errors()->first()], 422);
        }

        $field = $request->integer('slot') === 1
            ? 'fingerprint_template_1'
            : 'fingerprint_template_2';

        $student->update([$field => $request->string('template')]);

        return response()->json([
            'message' => "Fingerprint jari {$request->integer('slot')} berhasil disimpan.",
        ]);
    }
}
