# JWT Learning API

Bu proje, JWT Bearer kimlik doğrulamasini adim adim ogrenmek icin hazirlanan ASP.NET Core Web API uygulamasidir.

## Bu asamada

- ASP.NET Core Web API projesinin temel yapisini tanimak
- API'yi yerel ortamda calistirmak
- Herkese acik `GET /health` endpoint'ini cagirmak
- Kullanıcı kaydı ve giriş endpoint’lerini eklemek
- Parolaları ASP.NET Core `PasswordHasher` ile hashlemek
- Kullanıcıları SQLite veritabanında saklamak
- Kullanıcıya bağlı not tablosunu EF Core migration ile oluşturmak
- JWT ile korunan, yalnızca kullanıcıya ait not endpoint'lerini eklemek
- Başarılı girişte imzalı JWT access token üretmek
- Access token süre ve issuer/audience ayarlarını yapılandırmak
- Bearer authentication ile korunan `/api/me` endpoint’i eklemek

## Gereksinimler

- .NET 10 SDK

## Calistirma

Proje klasorunde:

```bash
dotnet run
```

Uygulama `http://localhost:5295` adresinde calisir. Baska bir port gorursen `dotnet run` ciktisindaki adresi kullan.

Saglik kontrolu:

```bash
curl http://localhost:5295/health
```

Beklenen yanit:

```json
{"status":"ok"}
```

Istersen `JwtLearning.Api.http` dosyasindaki istegi VS Code REST Client eklentisiyle de calistirabilirsin.

## JWT login istegi

```bash
curl -X POST http://localhost:5295/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "ada@example.com",
    "password": "StrongPassword123!"
  }'
```

Basarili yanit; `accessToken`, kullanici bilgisi ve token bitis zamanini icerir:

```json
{
  "id": 1,
  "name": "Ada Lovelace",
  "email": "ada@example.com",
  "accessToken": "<jwt>",
  "expiresAt": "2026-12-19T19:17:14+00:00"
}
```

## Veritabani iliskisi

`Notes` tablosundaki `UserId`, `Users.Id` alanına yabancı anahtardır. Bir kullanıcının birden fazla notu olabilir. Veritabanı şeması EF Core migration ile güncellenir; uygulama başlarken bekleyen migration'lar uygulanır.

Bir kullanici silindiginde ona ait notlar da silinir.

## Not endpoint'leri

- `POST /api/notes`: Giriş yapan kullanıcı için not oluşturur. Kullanıcı kimliği JWT'deki `sub` claim'inden alınır; istek gövdesinden alınmaz.
- `GET /api/notes`: Yalnızca giriş yapan kullanıcının notlarını listeler.
- `GET /api/notes/{id}`: Yalnızca o kullanıcıya ait notu döndürür; başka kullanıcıya ait veya bulunmayan not için `404` döner.

## Siradaki adim

Notları güncelleme ve silme endpoint'lerini eklemek.
