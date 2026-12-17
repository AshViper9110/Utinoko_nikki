
<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>管理トップ | うちの子日記</title>

    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            font-family: sans-serif;
            background: #f5f6f8;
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

        .logout-button {
            background: #dc3545;
            color: white;
            border: none;
            padding: 9px 18px;
            border-radius: 5px;
            cursor: pointer;
        }

        .logout-button:hover {
            background: #bb2d3b;
        }

        /* メインコンテンツ */
        .container {
            padding: 35px;
        }

        .content {
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
        }

        h1 {
            font-size: 25px;
            margin-top: 0;
        }

        .welcome {
            color: #666;
            margin-bottom: 25px;
        }

        .menu-container {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            margin-top: 25px;
        }

        .menu-item {
            padding: 25px;
            background: #f8f9fa;
            border: 1px solid #ddd;
            border-radius: 8px;
            text-align: center;
        }

        .menu-item h3 {
            margin-top: 0;
        }

        @media (max-width: 600px) {
            .container {
                padding: 15px;
            }

            header {
                padding: 0 15px;
            }
        }
    </style>
</head>

<body>

<header>
    <h2>うちの子日記 管理システム</h2>

    <form action="{{ route('admin.logout') }}" method="POST">
        @csrf
        <button type="submit" class="logout-button">
            ログアウト
        </button>
    </form>
</header>

<main class="container">

    <div class="content">

        <h1>管理トップ</h1>

        <p class="welcome">
            {{ session('admin_user_name') }} さん、ログイン中です。
        </p>

        <hr>

        <h2>管理メニュー</h2>

        <div class="menu-container">

            <a href="{{ route('admin.elder-users.index') }}"
               class="menu-item"
               style="display:block; color:inherit; text-decoration:none;">

                <h3>高齢者ユーザー管理</h3>
                <p>高齢者ユーザーの情報を管理します。</p>

            </a>

            <a href="{{ route('admin.family-users.index') }}"
               class="menu-item"
               style="display:block; color:inherit; text-decoration:none;">

                <h3>家族ユーザー管理</h3>
                <p>家族ユーザーの情報を管理します。</p>
            </a>

            <a href="{{ route('admin.games.index') }}"
               class="menu-item"
               style="display:block; color:inherit; text-decoration:none;">

                <h3>ゲーム管理</h3>

                <p>登録されているゲームの情報を確認します。</p>

            </a>

            <a href="{{ route('admin.videos.index') }}"
               class="menu-item"
               style="display:block; color:inherit; text-decoration:none;">

                <h3>動画管理</h3>

                <p>登録されている動画の情報を確認します。</p>

            </a>

            <a href="{{ route('admin.items.index') }}"
               class="menu-item"
               style="display:block; color:inherit; text-decoration:none;">

                <h3>アイテム管理</h3>
                <p>登録されているアイテムの情報を管理します。</p>
            </a>

            <a href="{{ route('admin.animals.index') }}"
               class="menu-item"
               style="display:block; color:inherit; text-decoration:none;">
                <h3>動物管理</h3>
                <p>登録されている動物の情報を確認します。</p>
            </a>

        </div>

    </div>

</main>

</body>
</html>
