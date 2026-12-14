<?php
namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;

class VideosSeeder extends Seeder
{
    public function run(): void
    {
        DB::table('videos')->insert([
            [
                'name' => 'サンプル動画1',
                'url' => 'https://emedia39.github.io/portfolio/Media/131_Game-Video.mp4',
                'created_at' => now(),
                'updated_at' => now(),
            ],
        ]);
    }
}
