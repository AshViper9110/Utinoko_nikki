<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <title>高齢者ユーザー詳細 | うちの子日記</title>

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

        .container {
            padding: 35px;
        }

        .content {
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.04);
            max-width: 900px;
        }

        h1 {
            font-size: 25px;
            margin-top: 0;
        }

        .detail-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 25px;
        }

        .detail-table th,
        .detail-table td {
            padding: 18px;
            border-bottom: 1px solid #ddd;
            text-align: left;
            overflow-wrap: anywhere;
        }

        .detail-table th {
            width: 200px;
            background: #f1f3f5;
        }

        .back-link {
            display: inline-block;
            margin-top: 25px;
            padding: 10px 20px;
            background: #343a40;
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

            .detail-table th {
                width: 110px;
            }
        }
    </style>
</head>

<body>

<header>
    <h2>うちの子日記 管理システム</h2>

    <div class="header-buttons">

        <a href="{{ route('admin.elder-users.index') }}"
           class="back-button">
            一覧へ戻る
        </a>

        <form action="{{ route('admin.logout') }}" method="POST">
            @csrf
            <button type="submit" class="logout-button">
                ログアウト
            </button>
        </form>

    </div>
</header>

<main class="container">

    <div class="content">

        <h1>高齢者ユーザー詳細</h1>

        <p>高齢者ユーザーの登録情報を確認できます。</p>

        <table class="detail-table">
            <tbody>
            <tr>
                <th>ID</th>
                <td>{{ $elderUser->id }}</td>
            </tr>

            <tr>
                <th>名前</th>
                <td>{{ $elderUser->name }}</td>
            </tr>
            </tbody>
        </table>

        <h2>紐付いている家族ユーザー</h2>

        @if ($familyLinks->isEmpty())
            <p>紐付いている家族ユーザーはいません。</p>
        @else
            <table class="detail-table">
                <thead>
                <tr>
                    <th>ID</th>
                    <th>名前</th>
                    <th>関係性</th>
                </tr>
                </thead>

                <tbody>
                @foreach ($familyLinks as $family)
                    <tr>
                        <td>{{ $family->id }}</td>
                        <td>{{ $family->name }}</td>
                        <td>{{ $family->relationship }}</td>
                    </tr>
                @endforeach
                </tbody>
            </table>
        @endif

        <a href="{{ route('admin.elder-users.index') }}"
           class="back-link">
            一覧に戻る
        </a>

    </div>

</main>

</body>
</html>
