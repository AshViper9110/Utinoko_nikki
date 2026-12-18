<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::table('elder_users', function (Blueprint $table) {
            $table->dateTime('link_code_expires_at')->nullable();
        });

        // 既存のリンクは承認済みとして扱う
        Schema::table('family_links', function (Blueprint $table) {
            $table->string('status', 10)->default('approved');
        });
    }

    public function down(): void
    {
        Schema::table('family_links', function (Blueprint $table) {
            $table->dropColumn('status');
        });
        Schema::table('elder_users', function (Blueprint $table) {
            $table->dropColumn('link_code_expires_at');
        });
    }
};
