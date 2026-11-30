# RINGER（RingerScripts）

ワープやブリンク、必殺技を使って相手のゴールにパックを入れ合う、2対2の2D対戦型エアホッケーです。
このリポジトリには、チーム制作のうち **保坂 雅樹が担当したスクリプト** を掲載しています。

| 項目 | 内容 |
| --- | --- |
| 制作環境 | Unity / C#（VContainer、UniRx、UniTask、Input System） |
| 制作期間 | 6か月 |
| 制作人数 | 9人（プログラマーとして参加） |
| 担当箇所 | タイトル・タイトルメニュー・リザルト（VContainer、MVP アーキテクチャ）／キャラクターセレクト画面／サウンド機能 |

※ Unity プロジェクト全体は含まれていないため、このリポジトリ単体ではビルドできません。

## フォルダ構成

| フォルダ | 内容 |
| --- | --- |
| `Title` | タイトル画面（スタートメニュー）の Model / View / Presenter と、VContainer の LifetimeScope |
| `Title/Menu` | 設定メニュー（操作説明・ルール・サウンド設定・クレジット） |
| `CharacterSelect` | キャラクターセレクト画面、ループするスクロール UI、スキル詳細表示 |
| `Result` | リザルト画面の Model / View / Presenter |
| `SoundService` | BGM・SE の再生、BGM のクロスフェード、音量設定 |
| `ControllerRegistration` | プレイヤーのコントローラー登録（エントリー）処理 |

## 設計で意識したこと

### VContainer による依存関係の整理
このプロジェクトで初めて VContainer を学び、使用しました。シーンごとの LifetimeScope に、生成と依存関係の解決をまとめています。
各クラスは必要なものをコンストラクタで受け取るだけにし、シングルトンへの依存を減らしました。
画面の起点は `RegisterEntryPoint` で登録し、初期化とシーン終了時の入力解除・購読の破棄は、`IInitializable` と `IDisposable` で VContainer のライフサイクルに任せています。

### 依存の循環を防ぐ構成
タイトル画面のスタートメニューと設定メニューを行き来する処理で、2つの Presenter が互いを参照し合い、依存関係が循環しそうになりました。
そこで上位に `TitleManager` を置き、各 Presenter は「メニューを開閉したい」というイベントを呼ぶだけにして、画面の表示と入力の切り替えを1か所にまとめました。
これにより依存の向きが一方向にそろい、それぞれの画面を独立して修正できるようになりました。

## 作者

保坂 雅樹（yozakurasun）
- GitHub：https://github.com/yozakurasun
- ポートフォリオ：https://2450dg0013.weebly.com/
