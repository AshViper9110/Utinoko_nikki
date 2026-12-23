<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('elder_link_codes', function (Blueprint $table) {
            $table->id();

            // 高齢者ユーザーID
            $table->foreignId('elder_id')
                ->constrained('elder_users')
                ->cascadeOnDelete();

            // 認証コード
            $table->string('link_code', 8)->unique();

            // 認証コードの有効期限
            $table->dateTime('link_code_expires_at');

            // 申請した家族ユーザーID
            $table->foreignId('family_user_id')
                ->nullable()
                ->constrained('family_users')
                ->nullOnDelete();

            // 続柄
            $table->string('relationship', 50)->nullable();

            // 申請状態
            $table->string('status', 20)->default('unused');

            $table->dateTime('created_at')->useCurrent();

            $table->dateTime('updated_at')
                ->useCurrent()
                ->useCurrentOnUpdate();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('elder_link_codes');
    }
};
