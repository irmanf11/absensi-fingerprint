<?php

namespace App\Filament\Widgets;

use App\Models\Attendance;
use App\Models\Student;
use Filament\Widgets\StatsOverviewWidget as BaseWidget;
use Filament\Widgets\StatsOverviewWidget\Stat;

class AttendanceOverview extends BaseWidget
{
    protected static ?int $sort = 1;

    protected function getStats(): array
    {
        $totalSiswa = Student::count();

        $absenHariIni = Attendance::whereDate('date', now()->toDateString())->count();

        $belumEnroll = Student::whereNull('fingerprint_template_1')
            ->whereNull('fingerprint_template_2')
            ->count();

        $persentase = $totalSiswa > 0
            ? round(($absenHariIni / $totalSiswa) * 100, 1)
            : 0;

        return [
            Stat::make('Total Siswa', $totalSiswa)
                ->description('Siswa terdaftar di sistem')
                ->icon('heroicon-o-user-group')
                ->color('primary'),

            Stat::make('Hadir Hari Ini', $absenHariIni)
                ->description("{$persentase}% dari total siswa")
                ->icon('heroicon-o-check-circle')
                ->color('success'),

            Stat::make('Belum Enroll Fingerprint', $belumEnroll)
                ->description('Siswa belum punya sidik jari terdaftar')
                ->icon('heroicon-o-finger-print')
                ->color($belumEnroll > 0 ? 'warning' : 'success'),
        ];
    }
}
