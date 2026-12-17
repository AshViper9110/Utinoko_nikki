<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <title>動物詳細 | うちの子日記</title>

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

        .detail-list {
            margin-top: 25px;
        }

        .detail-item {
            display: flex;
            padding: 18px 10px;
            border-bottom: 1px solid #ddd;
        }

        .detail-item strong {
            width: 180px;
            flex-shrink: 0;
        }

        .back-link {
            display: inline-block;
            margin-top: 25px;
            padding: 10px 20px;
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

            .detail-item {
                flex-direction: column;
                gap: 8px;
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

        <h1>動物詳細</h1>

        <p>登録されている動物の詳細情報です。</p>

        <div class="detail-list">

            <div class="detail-item">
                <strong>動物ID</strong>
                <span>{{ $animal->id }}</span>
            </div>

            <div class="detail-item">
                <strong>動物名</strong>
                <span>{{ $animal->name }}</span>
            </div>

            <div class="detail-item">
                <strong>登録日時</strong>
                <span>{{ $animal->created_at }}</span>
            </div>

            <div class="detail-item">
                <strong>更新日時</strong>
                <span>{{ $animal->updated_at }}</span>
            </div>

        </div>

        <a href="{{ route('admin.animals.index') }}" class="back-link">
            動物一覧に戻る
        </a>

    </div>
</div>

</body>
</html>
