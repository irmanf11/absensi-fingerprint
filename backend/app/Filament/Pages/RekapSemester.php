<?php

namespace App\Filament\Pages;

use App\Models\Attendance;
use App\Models\Student;
use Carbon\Carbon;
use Carbon\CarbonPeriod;
use Filament\Forms;
use Filament\Forms\Concerns\InteractsWithForms;
use Filament\Forms\Contracts\HasForms;
use Filament\Pages\Page;
use Filament\Tables;
use Filament\Tables\Concerns\InteractsWithTable;
use Filament\Tables\Contracts\HasTable;
use Filament\Tables\Table;
use Illuminate\Database\Eloquent\Builder;

class RekapSemester extends Page implements HasForms, HasTable
{
    use InteractsWithForms;
    use InteractsWithTable;

    protected static ?string $navigationIcon = 'heroicon-o-chart-bar';
    protected static ?string $navigationLabel = 'Rekap Semester';
    protected static ?string $navigationGroup = 'Laporan';
    protected static ?string $title = 'Rekap Absensi per Semester';

    protected static string $view = 'filament.pages.rekap-semester';

    public ?string $from = null;
    public ?string $to = null;

    public function mount(): void
    {
        // Default: semester berjalan disamakan dengan 6 bulan terakhir s/d hari ini.
        // Admin bebas ganti rentang sesuai tanggal awal/akhir semester di sekolah.
        $this->from = now()->subMonths(6)->startOfMonth()->toDateString();
        $this->to = now()->toDateString();
    }

    public function form(Forms\Form $form): Forms\Form
    {
        return $form->schema([
            Forms\Components\DatePicker::make('from')
                ->label('Awal Semester')
                ->required()
                ->live(),
            Forms\Components\DatePicker::make('to')
                ->label('Akhir Semester')
                ->required()
                ->live(),
        ]);
    }

    public function updated($property): void
    {
        if (in_array($property, ['from', 'to'])) {
            $this->resetTable();
        }
    }

    /**
     * Jumlah hari efektif sekolah (Senin-Jumat) dalam rentang tanggal.
     * Sesuaikan di sini kalau sekolah Anda punya hari libur/kalender khusus.
     */
    protected function totalHariEfektif(): int
    {
        if (!$this->from || !$this->to) {
            return 0;
        }

        $period = CarbonPeriod::create($this->from, $this->to);
        $count = 0;
        foreach ($period as $date) {
            if (!$date->isWeekend()) {
                $count++;
            }
        }

        return $count;
    }

    public function table(Table $table): Table
    {
        return $table
            ->query(
                Student::query()
                    ->withCount(['attendances' => function (Builder $q) {
                        $q->whereBetween('date', [$this->from, $this->to]);
                    }])
            )
            ->columns([
                Tables\Columns\TextColumn::make('nis')->label('NIS'),
                Tables\Columns\TextColumn::make('name')->label('Nama')->searchable(),
                Tables\Columns\TextColumn::make('class')->label('Kelas')->sortable(),
                Tables\Columns\TextColumn::make('attendances_count')
                    ->label('Hadir')
                    ->sortable(),
                Tables\Columns\TextColumn::make('hari_efektif')
                    ->label('Hari Efektif')
                    ->state(fn () => $this->totalHariEfektif()),
                Tables\Columns\TextColumn::make('persentase')
                    ->label('Persentase')
                    ->state(function (Student $record) {
                        $total = $this->totalHariEfektif();
                        if ($total === 0) {
                            return '-';
                        }
                        $pct = round(($record->attendances_count / $total) * 100, 1);
                        return "{$pct}%";
                    }),
            ])
            ->filters([
                Tables\Filters\SelectFilter::make('class')
                    ->label('Kelas')
                    ->options(fn () => Student::query()->distinct()->pluck('class', 'class')->toArray()),
            ])
            ->defaultSort('name');
    }
}
