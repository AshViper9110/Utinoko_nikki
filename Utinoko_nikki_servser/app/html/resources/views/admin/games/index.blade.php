<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <title>ゲーム管理 | うちの子日記</title>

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

        /* 検索 */
        .search-area {
            display: flex;
            gap: 10px;
            margin: 25px 0;
        }

        .search-area input {
            width: 350px;
            max-width: 100%;
            padding: 11px;
            border: 1px solid #ccc;
            border-radius: 5px;
            font-size: 15px;
        }

        .search-button {
            padding: 10px 22px;
            background: #343a40;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

        .reset-button {
            padding: 10px 18px;
            background: #6c757d;
            color: white;
            border-radius: 5px;
            text-decoration: none;
        }

        /* テーブル */
        .table-wrapper {
            overflow-x: auto;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            min-width: 650px;
        }

        th, td {
            padding: 15px;
            border-bottom: 1px solid #ddd;
            text-align: left;
        }

        th {
            background: #f1f3f5;
        }

        .detail-button {
            display: inline-block;
            padding: 8px 16px;
            background: #343a40;
            color: white;
            text-decoration: none;
            border-radius: 5px;
            font-size: 14px;
        }

        .detail-button:hover {
            background: #495057;
        }

        .empty-message {
            text-align: center;
            padding: 30px;
            color: #777;
        }

        /* ページネーション */
        .pagination {
            display: flex;
            justify-content: center;
            gap: 8px;
            margin-top: 25px;
            flex-wrap: wrap;
        }

        .pagination a,
        .pagination span {
            padding: 8px 13px;
            border: 1px solid #ddd;
            border-radius: 5px;
            text-decoration: none;
            color: #343a40;
        }

        .pagination .active {
            background: #343a40;
            color: white;
            border-color: #343a40;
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

            .search-area {
                flex-wrap: wrap;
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

        <h1>ゲーム管理</h1>

        <p>登録されているゲームの情報を確認できます。</p>

        <form method="GET"
              action="{{ route('admin.games.index') }}"
              class="search-area">

            <input
                type="text"
                name="keyword"
                value="{{ $keyword }}"
                placeholder="ゲーム名・IDで検索"
            >

            <button type="submit" class="search-button">
                検索
            </button>

            <a href="{{ route('admin.games.index') }}"
               class="reset-button">
                リセット
            </a>
        </form>

        <p>登録ゲーム数：{{ $games->total() }}件</p>

        <div class="table-wrapper">
            <table>
                <thead>
                <tr>
                    <th>ID</th>
                    <th>ゲーム名</th>
                    <th>ゲーム種類</th>
                    <th>登録日時</th>
                    <th>詳細</th>
                </tr>
                </thead>

                <tbody>
                @forelse ($games as $game)
                    <tr>
                        <td>{{ $game->id }}</td>
                        <td>{{ $game->name }}</td>
                        <td>{{ $game->type }}</td>
                        <td>{{ $game->created_at }}</td>
                        <td>
                            <a
                                href="{{ route('admin.games.show', $game->id) }}"
                                class="detail-button"
                            >
                                詳細確認
                            </a>
                        </td>
                    </tr>
                @empty
                    <tr>
                        <td colspan="5" class="empty-message">
                            ゲームが登録されていません。
                        </td>
                    </tr>
                @endforelse
                </tbody>
            </table>
        </div>

        <div class="pagination">
            {{ $games->links() }}
        </div>

    </div>
</div>

</body>
</html>
