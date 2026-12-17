<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="UTF-8">
    <title>動画管理 | ADMIN PANEL</title>

    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            font-family: Arial, sans-serif;
            background: #f3f4f6;
            color: #333;
        }

        header {
            background: #333;
            color: white;
            padding: 18px 30px;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        header a {
            color: white;
            text-decoration: none;
            margin-left: 20px;
        }

        .container {
            max-width: 1100px;
            margin: 40px auto;
            padding: 30px;
            background: white;
            border-radius: 8px;
        }

        h2 {
            margin-top: 0;
        }

        .search {
            margin-bottom: 20px;
        }

        input {
            padding: 9px;
            width: 250px;
        }

        button {
            padding: 9px 16px;
            background: #333;
            color: white;
            border: none;
            cursor: pointer;
        }

        table {
            width: 100%;
            border-collapse: collapse;
        }

        th, td {
            padding: 13px;
            border-bottom: 1px solid #ddd;
            text-align: left;
        }

        th {
            background: #f0f0f0;
        }

        .detail {
            color: #2563eb;
            text-decoration: none;
        }

        .pagination {
            margin-top: 20px;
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

        @media (max-width: 600px) {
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

    <h2>動画管理</h2>

    <form method="GET" action="{{ route('admin.videos.index') }}" class="search">
        <input
            type="text"
            name="keyword"
            value="{{ $keyword }}"
            placeholder="動画名・IDで検索"
        >

        <button type="submit">検索</button>
    </form>

    <p>登録動画数：{{ $videos->total() }}件</p>

    <table>
        <thead>
        <tr>
            <th>ID</th>
            <th>動画名</th>
            <th>登録日時</th>
            <th>詳細</th>
        </tr>
        </thead>

        <tbody>
        @forelse ($videos as $video)
            <tr>
                <td>{{ $video->id }}</td>
                <td>{{ $video->name }}</td>
                <td>{{ $video->created_at }}</td>

                <td>
                    <a
                        href="{{ route('admin.videos.show', $video->id) }}"
                        class="detail"
                    >
                        詳細確認
                    </a>
                </td>
            </tr>
        @empty
            <tr>
                <td colspan="4">
                    動画が登録されていません。
                </td>
            </tr>
        @endforelse
        </tbody>
    </table>

    <div class="pagination">
        {{ $videos->links() }}
    </div>

</div>

</body>
</html>
