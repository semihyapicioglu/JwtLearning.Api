# JWT Learning API

Bu proje, JWT Bearer kimlik doğrulamasini adim adim ogrenmek icin hazirlanan ASP.NET Core Web API uygulamasidir.

## Bu asamada

- ASP.NET Core Web API projesinin temel yapisini tanimak
- API'yi yerel ortamda calistirmak
- Herkese acik `GET /health` endpoint'ini cagirmak
- Kullanıcı kaydı ve giriş endpoint’lerini eklemek
- Parolaları ASP.NET Core `PasswordHasher` ile hashlemek
- Kullanıcıları SQLite veritabanında saklamak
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

## Siradaki adim

JWT doğrulama adımını tamamladık. Bir sonraki aşamada kullanıcıya ait kaynakları ekleyebiliriz.
