# ToDo Task API

ポートフォリオ向けの **Todo / Task 管理 REST API** です。  
単なる CRUD ではなく、認証・認可・DTO・Service 層・Validation・例外処理・検索・ソート・ページネーションを含む、実務寄りの構成を意識して実装しています。

---

## プロジェクト概要

ログインしたユーザーが自分の Todo を CRUD でき、管理者（Admin）は全ユーザーの Todo を一覧できる API です。  
レスポンス形式を `ApiResponse<T>` で統一し、例外は Middleware で JSON に変換します。

---

## 使用技術

| カテゴリ | 技術 |
|---------|------|
| ランタイム | .NET 8 |
| Web | ASP.NET Core Web API |
| ORM | EF Core 8 |
| DB | PostgreSQL 16 |
| 認証 | JWT Bearer |
| 認可 | Role ベース（User / Admin） |
| マッピング | AutoMapper |
| バリデーション | FluentValidation |
| API ドキュメント | Swagger (Swashbuckle) |
| パスワード | BCrypt |
| コンテナ | Docker / docker-compose |
| テスト | xUnit, EF Core InMemory |

---

## 機能一覧

### 認証
- ユーザー登録（メール重複チェック、パスワードハッシュ化）
- ログイン（JWT 発行）
- ログインユーザー情報取得

### Todo（一般ユーザー）
- 作成 / 一覧 / 詳細 / 更新 / 削除
- 完了・未完了の切り替え（PATCH）
- **自分の Todo のみ** 取得・操作可能
- タイトル検索、完了状態フィルター
- 作成日・期限日ソート、ページネーション

### 管理者
- 全ユーザーの Todo 一覧（所有者メール付き）

---

## API 一覧

| メソッド | パス | 認証 | 説明 |
|---------|------|------|------|
| POST | `/auth/register` | 不要 | ユーザー登録 |
| POST | `/auth/login` | 不要 | ログイン（JWT 取得） |
| GET | `/auth/me` | 要 | 自分のユーザー情報 |
| GET | `/todos` | 要 | 自分の Todo 一覧 |
| GET | `/todos/{id}` | 要 | 自分の Todo 詳細 |
| POST | `/todos` | 要 | Todo 作成 |
| PUT | `/todos/{id}` | 要 | Todo 更新 |
| DELETE | `/todos/{id}` | 要 | Todo 削除 |
| PATCH | `/todos/{id}/complete` | 要 | 完了状態切り替え |
| GET | `/admin/todos` | Admin | 全 Todo 一覧 |

### 一覧クエリパラメータ（`/todos`, `/admin/todos`）

| パラメータ | 例 | 説明 |
|-----------|-----|------|
| `search` | `買い物` | タイトル部分一致 |
| `isCompleted` | `true` | 完了状態フィルター |
| `sortBy` | `CreatedAt` / `DueDate` | ソート項目 |
| `sortDirection` | `asc` / `desc` | ソート方向 |
| `pageNumber` | `1` | ページ番号 |
| `pageSize` | `10` | 1 ページ件数（最大 100） |

### レスポンス形式（例）

```json
{
  "success": true,
  "message": "ログインに成功しました。",
  "data": { },
  "errors": null
}
```

---

## DB 設計

### Users

| 列 | 型 | 説明 |
|----|-----|------|
| Id | uuid | PK |
| Email | string | ユニーク |
| PasswordHash | string | BCrypt ハッシュ |
| Role | string | `User` / `Admin` |
| CreatedAt | datetime | 作成日時 |
| UpdatedAt | datetime | 更新日時 |

### Todos

| 列 | 型 | 説明 |
|----|-----|------|
| Id | uuid | PK |
| UserId | uuid | FK → Users |
| Title | string | タイトル |
| Description | string? | 説明 |
| IsCompleted | bool | 完了フラグ |
| DueDate | datetime? | 期限 |
| CreatedAt | datetime | 作成日時 |
| UpdatedAt | datetime | 更新日時 |

---

## 認証方法

1. `POST /auth/login` でトークンを取得
2. 以降のリクエストにヘッダーを付与  
   `Authorization: Bearer {token}`
3. JWT Claims: `UserId`（NameIdentifier）, `Email`, `Role`

**初期 Admin（シード）**

| 項目 | 値 |
|------|-----|
| Email | `admin@example.com` |
| Password | `Admin1234!` |

---

## 起動手順（ローカル）

### 前提
- .NET 8 SDK
- PostgreSQL（ローカルまたは Docker で DB のみ起動）

### 1. 接続文字列

`appsettings.json` の `ConnectionStrings:DefaultConnection` を環境に合わせて編集してください。

### 2. マイグレーション（初回）

```bash
dotnet ef database update
```

起動時にも `MigrateAsync` を実行するため、通常は `dotnet run` だけでも構いません。

### 3. API 起動

```bash
dotnet run
```

ブラウザで Swagger: `https://localhost:5001/swagger` または `http://localhost:5000/swagger`

---

## Docker 起動手順

```bash
docker compose up --build
```

| サービス | URL / ポート |
|---------|----------------|
| API | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger |
| PostgreSQL | localhost:5432 |

停止:

```bash
docker compose down
```

---

## Swagger 確認方法

1. API を起動
2. `/swagger` を開く
3. `POST /auth/login` でトークン取得
4. 右上 **Authorize** → `Bearer {token}` を入力
5. 保護された API を実行

---

## テスト実行方法

```bash
dotnet test
```

`Tests` プロジェクトに AuthService / TodoService の単体テスト（InMemory DB）を含めています。

---

## フォルダ構成

```
Controllers/          # リクエスト受付・レスポンス返却のみ
Services/             # 業務ロジック
Services/Interfaces/
Data/                 # DbContext, Migrations, Seeder
Models/               # エンティティ
Dtos/Requests/
Dtos/Responses/
Mappings/             # AutoMapper
Middleware/           # 例外処理
Common/               # 共通型・例外・JWT 設定
Validators/           # FluentValidation
Tests/                # xUnit
```

---

## 工夫した点

- Controller に業務ロジックを置かず、Service 層に集約
- Request / Response DTO を分離し、AutoMapper で Entity と変換
- FluentValidation + 統一 `ApiResponse` でバリデーションエラーを返却
- カスタム例外 + Exception Middleware で 404 / 401 / 403 / 409 を明示
- Todo 一覧に検索・フィルター・ソート・ページネーションを実装
- JWT に UserId / Email / Role を Claims として格納
- 他人の Todo へのアクセスは Service 層で Forbidden
- Docker Compose で API + PostgreSQL を一括起動
- 起動時マイグレーション + Admin シードで動作確認を容易に

---

## 今後の改善点

- Refresh Token / トークン失効
- ユーザー自身のパスワード変更
- Admin による Todo の更新・削除
- グローバルなレート制限
- 構造化ログ（Serilog）とヘルスチェック
- CI/CD（GitHub Actions）と統合テストの拡充
- API バージョニング

---

## ライセンス

ポートフォリオ用途のサンプル実装です。
