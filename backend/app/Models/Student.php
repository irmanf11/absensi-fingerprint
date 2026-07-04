<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

class Student extends Model
{
    use HasFactory;

    protected $fillable = [
        'nis',
        'name',
        'class',
        'gender',
        'fingerprint_template_1',
        'fingerprint_template_2',
    ];

    // Jangan pernah expose template mentah ke Filament table/API list biasa
    protected $hidden = [
        'fingerprint_template_1',
        'fingerprint_template_2',
    ];

    public function attendances(): HasMany
    {
        return $this->hasMany(Attendance::class);
    }

    public function getHasFingerprint1Attribute(): bool
    {
        return !empty($this->fingerprint_template_1);
    }

    public function getHasFingerprint2Attribute(): bool
    {
        return !empty($this->fingerprint_template_2);
    }
}
