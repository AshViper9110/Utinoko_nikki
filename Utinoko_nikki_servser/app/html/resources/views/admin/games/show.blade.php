
<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <title>ゲーム詳細 | うちの子日記</title>

    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            font-family: sans-serif;
            background: #f5f6f8;
            color: #333;
        }

        /* ヘッダー */
        header {
            height: 65px;
            background: #343a40;
            color: white;
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 0 30px;
        }

        header h2 {
            font-size: 20px;
        }

        .header-buttons {
            display: flex;
            gap: 10px;
        }

        .header-buttons a,
        .logout-button {
            padding: 9px 16px;
            border: none;
            border-radius: 5px;
            text-decoration: none;
            color: white;
            cursor: pointer;
            font-size: 14px;
        }

        .back-button {
            background: #6c757d;
        }

        .logout-button {
            background: #dc3545;
        }

        /* メイン */
        .container {
            padding: 35px;
        }

        .content {
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.04);
        }

        h1 {
            font-size: 25px;
            margin-top: 0;
        }

        .detail-row {
            padding: 18px 0;
            border-bottom: 1px solid #ddd;
        }

        .label {
            font-weight: bold;
            margin-bottom: 8px;
        }

        .back-link {
            display: inline-block;
            margin-top: 25px;
            padding: 10px 18px;
            background: #6c757d;
            color: white;
            text-decoration: none;
            border-radius: 5px;
        }

        @media (max-width: 600px) {
            .container {
                padding: 15px;
            }

            .content {
                padding: 18px;
            }

            header {
                padding: 0 15px;
            }

            header h2 {
                font-size: 15px;
            }
        }
    </style>
</head>

<body>

<header>
    <h2>うちの子日記 管理システム</h2>

    <div class="header-buttons">
        <a href="{{ route('admin.dashboard') }}" class="back-button">
            管理トップ
        </a>

        <form action="{{ route('admin.logout') }}" method="POST">
            @csrf
            <button type="submit" class="logout-button">
                ログアウト
            </button>
        </form>
    </div>
</header>

<div class="container">
    <div class="content">

        <h1>ゲーム詳細</h1>

        <div class="detail-row">
            <div class="label">ゲームID</div>
            <div>{{ $game->id }}</div>
        </div>

        <div class="detail-row">
            <div class="label">ゲーム名</div>
            <div>{{ $game->name }}</div>
        </div>

        <div class="detail-row">
            <div class="label">登録日時</div>
            <div>{{ $game->created_at }}</div>
        </div>

        <div class="detail-row">
            <div class="label">更新日時</div>
            <div>{{ $game->updated_at }}</div>
        </div>

        <a href="{{ route('admin.games.index') }}" class="back-link">
            ← ゲーム一覧に戻る
        </a>

    </div>
</div>

</body>
</html>
