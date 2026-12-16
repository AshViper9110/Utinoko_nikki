<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="UTF-8">
    <title>動画詳細 | ADMIN PANEL</title>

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
        }

        header a {
            color: white;
            text-decoration: none;
            margin-left: 20px;
        }

        .container {
            max-width: 800px;
            margin: 40px auto;
            padding: 30px;
            background: white;
            border-radius: 8px;
        }

        h2 {
            margin-top: 0;
        }

        .detail-row {
            padding: 16px 0;
            border-bottom: 1px solid #ddd;
        }

        .label {
            font-weight: bold;
            margin-bottom: 8px;
        }

        .video-container {
            width: 100%;
            max-width: 720px;
            margin-top: 10px;
        }

        .video-container video,
        .video-container iframe {
            width: 100%;
            aspect-ratio: 16 / 9;
            display: block;
            border: none;
            border-radius: 8px;
        }

        .video-container video {
            background: #000;
        }

        .url {
            overflow-wrap: anywhere;
        }

        .back {
            display: inline-block;
            margin-top: 25px;
            color: #2563eb;
            text-decoration: none;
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

    <h2>動画詳細</h2>

    <div class="detail-row">
        <div class="label">ID</div>
        <div>{{ $video->id }}</div>
    </div>

    <div class="detail-row">
        <div class="label">動画名</div>
        <div>{{ $video->name }}</div>
    </div>

    {{-- 動画再生 --}}
    <div class="detail-row">

        <div class="label">動画再生</div>

        <div class="video-container">

            @php
                $url = $video->url;
                $youtubeId = null;

                if (preg_match(
                    '/(?:youtube\.com\/watch\?v=|youtu\.be\/|youtube\.com\/embed\/)([a-zA-Z0-9_-]{11})/',
                    $url,
                    $matches
                )) {
                    $youtubeId = $matches[1];
                }
            @endphp

            @if ($youtubeId)

                {{-- YouTube動画 --}}
                <iframe
                    src="https://www.youtube.com/embed/{{ $youtubeId }}"
                    title="{{ $video->name }}"
                    allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share"
                    allowfullscreen>
                </iframe>

            @elseif (preg_match('/\.mp4(?:\?.*)?$/i', $url))

                {{-- MP4動画 --}}
                <video controls preload="metadata">
                    <source src="{{ $url }}" type="video/mp4">
                    お使いのブラウザは動画再生に対応していません。
                </video>

            @else

                <p>このURL形式には対応していません。</p>

            @endif

        </div>
    </div>

    {{-- 動画URL --}}
    <div class="detail-row">
        <div class="label">動画URL</div>

        <div class="url">
            <a
                href="{{ $video->url }}"
                target="_blank"
                rel="noopener noreferrer"
            >
                {{ $video->url }}
            </a>
        </div>
    </div>

    <div class="detail-row">
        <div class="label">登録日時</div>
        <div>{{ $video->created_at }}</div>
    </div>

    <div class="detail-row">
        <div class="label">更新日時</div>
        <div>{{ $video->updated_at }}</div>
    </div>

    <a href="{{ route('admin.videos.index') }}" class="back">
        ← 動画一覧に戻る
    </a>

</div>

</body>
</html>
