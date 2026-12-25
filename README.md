# HotelManagementWebApi

Bu projede katmanlı mimari kullanılmıştır.Bu mimarideki katmanlar birbirinden bağımsızdır.Her katman kendisini ilgilendiren işi yapar.Burada 7 katman kullanılmıştır.

## Kurulum
```bash
git clone [<repo-url>](https://github.com/ibrahimCali27/HotelManagementWebApi.git)
cd HotelManagementWebApi
npm install
```
## Kullanım
```bash
npm start
```
## Endpointler

### User
| Method | Endpoint | Açıklama | Yetki |
|--------|----------|----------|-------|
|POST|"auth/register"|Kullanıcı kaydı|Public|
|POST|"auth/login"|Kullanıcı girişi|Public|
|PUT|"users/me"|Kullanıcı bilgi güncelleme|Authorized|
|PUT|"users/me/balance"|Kullanıcı bakiye yükleme|Authorized|
|DELETE|"users/{id}"|Kullanıcı silme|Authorized|

### Room
| Method | Endpoint | Açıklama | Yetki |
|--------|----------|----------|-------|
|POST|"hotels/{Id}/create-room"|Oda oluşturma|HotelOwner|
|PUT|"hotels/{Id}/{RoomId}/update-room"|Odayı güncelleme|HotelOwner|
|GET|"hotel/check"|Rezervasyon tarihlerine göre müsait hoteli gösterme|Authorized|
|DELETE|"hotels/{Id}/{RoomId}"|Odayı Silme|HotelOwner|

### Reservation
| Method | Endpoint | Açıklama | Yetki |
|--------|----------|----------|-------|
| POST |"reservations/{HotelId}/{RoomId}/create"|Rezervasyon oluşturur|Guest|
|PUT|"reservations/{ReservationId}/update"|Rezervasyonu günceller|Guest|
|GET|"reservations/view"|Rezervasyonları gösterir|Guest-HotelOwner|
|DELETE|"reservations/cancel"|Rezervasyonu iptal eder|Authorize|

### Hotel
| Method | Endpoint | Açıklama | Yetki |
|--------|----------|----------|-------|
|POST|"hotel/create"|Hotel oluşturur|"HotelOwner"|
|PUT|"hotel/{id}"|Hoteli günceller|"HotelOwner"|
|GET|"hotel/view"|Hotelleri sıralar|Authorize|
|DELETE|"hotel/delete"|Hoteli siler|Admin|

### Comment
| Method | Endpoint | Açıklama | Yetki |
|--------|----------|----------|-------|
|POST|"hotels/{HotelId}/comment-create"|Yorun oluşturur|Guest|
|GET|"hotels/comments"|Yorumları gösterir|Authorize|

### Background
| Method | Endpoint | Açıklama | Yetki |
|--------|----------|----------|-------|
|PUT|"system/reservation/update"|Rezervasyonları günceller|Admin|

## Örnek Senaryo

### Senaryo: Kullanıcı Kaydı ve Rezervasyon yapma

#### 1.Kullanıcı Kaydı
```{
  "fullName": "Mustafa",
  "surname": "Yalçın",
  "email": "asdfasdf@email.com",
  "password": "444442220",
  "roles": 0
}
````
Çıkış:
``{
  "data": {
    *"token": "<JWTToken>",
    "userDto": {
      "fullName": "Mustafa",
      "surname": "Yalçın",
      "email": "asdfasdf@email.com",
      "balance": 0
    }
  },
  "success": true,
  "code": null,
  "message": "Kullanıcı başarıyla oluşturuldu."
}``


#### 2.Kullanıcı Girişi
``{
  "email": "asdfasdf@email.com",
  "password": "444442220"
}``
Çıkış:
``{
  "data": {
    *"token": "<JWTToken>",
    "userDto": {
      "fullName": "Mustafa",
      "surname": "Yalçın",
      "email": "asdfasdf@email.com",
      "balance": 0
    }
  },
  "success": true,
  "code": null,
  "message": "Başarıyla giriş yapıldı."
}``
* Token buraya test amaçlı eklenmiştir.
#### 3.Bakiye Yükleme
``{
  "balance": 500
}``

Çıkış:
``{
  "data": {
    "fullName": "Mustafa",
    "surname": "Yalçın",
    "email": "asdfasdf@email.com",
    "balance": 500
  },
  "success": true,
  "code": null,
  "message": "Bakiye eklenmiştir."
}``
#### 4.Rezervasyon Yapma
*Query:
``
HotelID:<HotelID>
RoomID:<RoomID>
``
*Json
``{
  "personCount": 1,
  "checkIn": "2026-12-30",
  "checkOut": "2026-12-31"
}``

Çıkış:
``
{
  "data": {
    "personCount": 1,
    "checkIn": "2026-12-30",
    "checkOut": "2026-12-31"
  },
  "success": true,
  "code": null,
  "message": "Rezervasyonunuz başarıyla oluşturuldu."
}``




