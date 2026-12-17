<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;

class GamesSeeder extends Seeder
{
    public function run(): void
    {
        DB::table('games')->insert([
            [
                'name' => 'ゲーム1',
                'type' => 0
            ],
            [
                'name' => 'ゲーム2',
                'type' => 1
            ],
            [
                'name' => 'ゲーム3',
                'type' => 2
            ],
            [
                'name' => 'ゲーム4',
                'type' => 3
            ],
            [
                'name' => 'ゲーム5',
                'type' => 4
            ],
            [
                'name' => 'ゲーム6',
                'type' => 5
            ],
        ]);
    }
}
