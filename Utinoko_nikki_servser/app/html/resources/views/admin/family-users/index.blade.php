<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>家族ユーザー管理 | うちの子日記</title>

    <style>
        * { box-sizing: border-box; }

        body {
            margin: 0;
            font-family: sans-serif;
            background: #f5f6f8;
            color: #333;
        }

        header {
            height: 65px;
            background: #343a40;
            color: white;
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 0 30px;
        }

        header h2 { font-size: 20px; }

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

        .back-button { background: #6c757d; }
        .logout-button { background: #dc3545; }

        .container { padding: 35px; }

        .content {
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.04);
        }

        h1 { font-size: 25px; margin-top: 0; }

        .search-form {
            display: flex;
            gap: 10px;
            margin: 25px 0;
        }

        .search-form input {
            padding: 10px;
            width: 300px;
            border: 1px solid #ccc;
            border-radius: 5px;
        }

        .search-form button {
            padding: 10px 20px;
            background: #343a40;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

        .search-form a {
            padding: 10px 15px;
            color: #333;
            text-decoration: none;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }

        th, td {
            padding: 15px;
            border-bottom: 1px solid #ddd;
            text-align: left;
        }

        th { background: #f1f3f5; }

        .detail-button {
            display: inline-block;
            padding: 7px 13px;
            background: #007bff;
            color: white;
            text-decoration: none;
            border-radius: 5px;
        }

        .pagination {
            margin-top: 20px;
        }

        @media (max-width: 600px) {
            .container { padding: 15px; }
            .content { padding: 18px; }
            header { padding: 0 15px; }
            header h2 { font-size: 15px; }
            .search-form input { width: 100%; }
            table { font-size: 13px; }
            th, td { padding: 10px; }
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
            <button type="submit" class="logout-button">ログアウト</button>
        </form>
    </div>
</header>

<main class="container">
    <div class="content">

        <h1>家族ユーザー管理</h1>
        <p>登録されている家族ユーザーを確認できます。</p>

        <form action="{{ route('admin.family-users.index') }}"
              method="GET"
              class="search-form">

            <input
                type="text"
                name="keyword"
                value="{{ $keyword }}"
                placeholder="名前・IDで検索">

            <button type="submit">検索</button>

            <a href="{{ route('admin.family-users.index') }}">クリア</a>
        </form>

        <table>
            <thead>
            <tr>
                <th>ID</th>
                <th>名前</th>
                <th>詳細</th>
            </tr>
            </thead>

            <tbody>
            @forelse ($familyUsers as $user)
                <tr>
                    <td>{{ $user->id }}</td>
                    <td>{{ $user->name }}</td>
                    <td>
                        <a href="{{ route('admin.family-users.show', $user->id) }}"
                           class="detail-button">
                            詳細確認
                        </a>
                    </td>
                </tr>
            @empty
                <tr>
                    <td colspan="3">該当する家族ユーザーはいません。</td>
                </tr>
            @endforelse
            </tbody>
        </table>

        <div class="pagination">
            {{ $familyUsers->links() }}
        </div>

        <p>
            全 {{ $familyUsers->total() }} 件
            （{{ $familyUsers->currentPage() }} ページ目）
        </p>

    </div>
</main>

</body>
</html>
