# \# PlatforCommandServices

# 

# Bu proje, \*\*.NET\*\* kullanılarak geliştirilmiş, olay güdümlü (event-driven) ve senkron/asenkron iletişim desenlerini barındıran mikroservis tabanlı bir uygulamadır. Servisler \*\*Docker\*\* ile konteynerize edilmiş ve \*\*Kubernetes (K8S)\*\* üzerinde çalışacak şekilde yapılandırılmıştır.

# 

# \## 🏗️ Sistem Mimarisi

# 

# Sistem, birbirinden bağımsız iki ana mikroservis ve bunlar arasındaki iletişimi sağlayan altyapı bileşenlerinden oluşur:

# 

# \* \*\*PlatformService:\*\* Yazılım platformlarının (ör. .NET, Docker, Kubernetes) kaydını ve yönetimini sağlar. Veritabanı olarak \*\*Microsoft SQL Server\*\* kullanır. Yeni bir platform oluşturulduğunda hem HTTP üzerinden anlık bildirim yapar hem de \*\*RabbitMQ\*\* mesaj kuyruğuna olay (event) yayınlar.

# \* \*\*CommandService:\*\* Platformlara ait komutların yönetimini sağlar. Kendi veri deposunu tutar ve \*\*RabbitMQ\*\* üzerinden gelen olayları dinleyerek (Event Processing) yeni eklenen platformları veritabanına senkronize eder. Ayrıca servis başlangıcında mevcut platformları çekmek için \*\*gRPC\*\* istemcisi kullanır.

# 

# \### İletişim Akışı

# 1\. \*\*Senkron İletişim (HTTP \& gRPC):\*\* `PlatformService` ve `CommandService` arasında doğrudan veri alışverişi için RESTful HTTP ve yüksek performanslı gRPC protokolleri kullanılır.

# 2\. \*\*Asenkron İletişim (Message Bus):\*\* `PlatformService` tarafından yayınlanan mesajlar \*\*RabbitMQ\*\* aracılığıyla `CommandService` tarafından tüketilir, böylece servisler arası gevşek bağlılık (loose coupling) sağlanır.

# 

# \---

# 

# \## 📂 Proje Yapısı

# 

# ```text

# PlatforCommandServices/

# ├── PlatformService/        # Platform yönetimi mikroservisi (.NET, EF Core, MSSQL, gRPC Server, RabbitMQ Publisher)

# ├── CommandService/         # Komut yönetimi mikroservisi (.NET, gRPC Client, RabbitMQ Subscriber)

# └── K8S/                    # Kubernetes deployment, service, PVC ve Ingress yapılandırma dosyaları

# ```

# 

# \---

# 

# \## 🛠️ Kullanılan Teknolojiler

# 

# \* \*\*Backend:\*\* .NET / ASP.NET Core Web API

# \* \*\*Veri Erişimi:\*\* Entity Framework Core, Microsoft SQL Server

# \* \*\*Servisler Arası İletişim:\*\* gRPC (Protobuf), REST (HTTP), RabbitMQ (Event Bus)

# \* \*\*Konteynerizasyon \& Orkestrasyon:\*\* Docker, Kubernetes (K8S), NGINX Ingress Controller

# 

# \---

# 

# \## 🚀 Kurulum ve Çalıştırma (Kubernetes)

# 

# Projeyi yerel Kubernetes kümenizde (Docker Desktop Kubernetes veya Minikube) ayağa kaldırmak için `K8S` klasörü altındaki manifest dosyalarını sırasıyla uygulayabilirsiniz:

# 

# \### 1. Kalıcı Depolama ve Veritabanı

# ```bash

# kubectl apply -f K8S/local-pvc.yaml

# kubectl apply -f K8S/mssql-plat-depl.yaml

# ```

# 

# \### 2. Mesaj Kuyruğu (RabbitMQ)

# ```bash

# kubectl apply -f K8S/rabbitmq-depl.yaml

# ```

# 

# \### 3. Mikroservisler ve Ağ Yönlendirme (Ingress)

# ```bash

# kubectl apply -f K8S/platforms-depl.yaml

# kubectl apply -f K8S/platforms-np-srv.yaml

# kubectl apply -f K8S/commands-depl.yaml

# kubectl apply -f K8S/ingress-srv.yaml

# ```

# 

# > \*\*Not:\*\* Yerel ortamda `platformcommandservice.com` alan adı üzerinden erişim sağlamak için işletim sisteminizin `hosts` dosyasına `127.0.0.1 platformcommandservice.com` satırını eklemeyi unutmayın.

# 

# \---

# 

# \## 📄 Lisans

# 

# Bu proje \[MIT Lisansı](LICENSE) altında lisanslanmıştır.



