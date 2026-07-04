<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('students', function (Blueprint $table) {
            $table->id();
            $table->string('nis')->unique();
            $table->string('name');
            $table->string('class'); // contoh: 7A, 8B, 9C
            $table->enum('gender', ['L', 'P']);
            $table->longText('fingerprint_template_1')->nullable(); // Jari 1 (XML FMD dari SDK)
            $table->longText('fingerprint_template_2')->nullable(); // Jari 2 (cadangan)
            $table->timestamps();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('students');
    }
};
