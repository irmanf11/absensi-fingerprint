<?php

namespace App\Filament\Widgets;

use App\Models\Attendance;
use Filament\Tables;
use Filament\Tables\Table;
use Filament\Widgets\TableWidget as BaseWidget;

class LatestAttendances extends BaseWidget
{
    protected static ?int $sort = 3;
    protected int | string | array $columnSpan = 'full';

    protected static ?string $heading = 'Absensi Terbaru';

    public function table(Table $table): Table
    {
        return $table
            ->query(
                Attendance::query()->latest('date')->latest('time')->limit(10)
            )
            ->columns([
                Tables\Columns\TextColumn::make('student.nis')->label('NIS'),
                Tables\Columns\TextColumn::make('student.name')->label('Nama'),
                Tables\Columns\TextColumn::make('student.class')->label('Kelas'),
                Tables\Columns\TextColumn::make('date')->label('Tanggal')->date('d M Y'),
                Tables\Columns\TextColumn::make('time')->label('Jam'),
                Tables\Columns\TextColumn::make('device.name')->label('Perangkat')->placeholder('-'),
            ])
            ->paginated(false);
    }
}
