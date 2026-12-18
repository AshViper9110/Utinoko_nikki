<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::table('elder_users', function (Blueprint $table) {
            $table->string('link_code', 6)->nullable()->unique();
        });

        // 既存の高齢者ユーザーにも連携コードを発行
        foreach (DB::table('elder_users')->whereNull('link_code')->pluck('id') as $id) {
            do {
                $code = (string) random_int(100000, 999999);
            } while (DB::table('elder_users')->where('link_code', $code)->exists());
            DB::table('elder_users')->where('id', $id)->update(['link_code' => $code]);
        }
    }

    public function down(): void
    {
        Schema::table('elder_users', function (Blueprint $table) {
            $table->dropColumn('link_code');
        });
    }
};
