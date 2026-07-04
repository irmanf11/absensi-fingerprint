<?php

namespace App\Filament\Resources;

use App\Filament\Resources\AttendanceResource\Pages;
use App\Models\Attendance;
use App\Models\Student;
use Filament\Resources\Resource;
use Filament\Tables;
use Filament\Tables\Table;

class AttendanceResource extends Resource
{
    protected static ?string $model = Attendance::class;

    protected static ?string $navigationIcon = 'heroicon-o-finger-print';
    protected static ?string $navigationLabel = 'Laporan Harian';
    protected static ?string $modelLabel = 'Absensi';
    protected static ?string $navigationGroup = 'Laporan';

    // Read only: data absensi hanya masuk lewat API dari client fingerprint
    public static function canCreate(): bool
    {
        return false;
    }

    public static function table(Table $table): Table
    {
        return $table
            ->modifyQueryUsing(fn ($query) => $query->latest('date')->latest('time'))
            ->columns([
                Tables\Columns\TextColumn::make('date')
                    ->label('Tanggal')
                    ->date('d M Y')
                    ->sortable(),
                Tables\Columns\TextColumn::make('time')
                    ->label('Jam')
                    ->sortable(),
                Tables\Columns\TextColumn::make('student.nis')->label('NIS'),
                Tables\Columns\TextColumn::make('student.name')->label('Nama Siswa')->searchable(),
                Tables\Columns\TextColumn::make('student.class')->label('Kelas')->sortable(),
                Tables\Columns\TextColumn::make('device.name')->label('Perangkat')->placeholder('-'),
            ])
            ->defaultSort('date', 'desc')
            ->filters([
                Tables\Filters\Filter::make('date')
                    ->form([
                        \Filament\Forms\Components\DatePicker::make('from')->label('Dari Tanggal'),
                        \Filament\Forms\Components\DatePicker::make('until')->label('Sampai Tanggal'),
                    ])
                    ->query(function ($query, array $data) {
                        return $query
                            ->when($data['from'] ?? null, fn ($q, $date) => $q->whereDate('date', '>=', $date))
                            ->when($data['until'] ?? null, fn ($q, $date) => $q->whereDate('date', '<=', $date));
                    }),
                Tables\Filters\SelectFilter::make('class')
                    ->label('Kelas')
                    ->relationship('student', 'class')
                    ->options(fn () => Student::query()->distinct()->pluck('class', 'class')->toArray()),
            ])
            ->actions([
                Tables\Actions\DeleteAction::make(),
            ]);
    }

    public static function getPages(): array
    {
        return [
            'index' => Pages\ListAttendances::route('/'),
        ];
    }
}
