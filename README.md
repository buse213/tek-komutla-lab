# \# Tek Komutla Laboratuvar

# 

# !\[CI](https://github.com/buse213/tek-komutla-lab/actions/workflows/ci.yml/badge.svg)

# 

# Güvenlik çalışmaları için küçük test ortamlarını (birkaç makine ve aralarındaki ağlar) \*\*tek komutla\*\* kuran, \*\*temiz hâline döndüren\*\* ve \*\*tamamen kaldıran\*\* bir komut satırı aracı.

# 

# Ortam elle değil, bir YAML dosyasında \*\*tarif edilerek\*\* kurulur (Infrastructure as Code). Aynı tarif her seferinde aynı ortamı verir ve başkasıyla kolayca paylaşılabilir.

# 

# \## Gereksinimler

# 

# \- Windows 10/11

# \- \[Docker Desktop](https://www.docker.com/products/docker-desktop) (çalışır durumda)

# 

# \## Kurulum

# 

# 1\. \[Releases](https://github.com/buse213/tek-komutla-lab/releases) sayfasından son sürümün zip dosyasını indir.

# 2\. Bir klasöre çıkar.

# 3\. O klasörde terminal aç ve `.\\lab.exe help` komutunu çalıştır.

# 

# \## Kullanım

# 

# ```

# lab up       <dosya.yaml>   Lab'ı kurar

# lab status   <dosya.yaml>   Makinelerin durumunu, IP'lerini ve portlarını gösterir

# lab reset    <dosya.yaml>   Lab'ı silip tariften tertemiz yeniden kurar

# lab down     <dosya.yaml>   Lab'ı tamamen kaldırır

# lab validate <dosya.yaml>   Tarifi kontrol eder, hataları listeler

# ```

# 

# Örnek:

# 

# ```

# .\\lab.exe up labs\\web-lab.yaml

# .\\lab.exe status labs\\web-lab.yaml

# .\\lab.exe down labs\\web-lab.yaml

# ```

# 

# \## Lab tarifi (YAML)

# 

# ```yaml

# name: web-lab

# 

# networks:

# &#x20; - name: dmz

# 

# machines:

# &#x20; - name: attacker

# &#x20;   image: kalilinux/kali-rolling

# &#x20;   networks: \[dmz]

# 

# &#x20; - name: target

# &#x20;   image: vulnerables/web-dvwa

# &#x20;   networks: \[dmz]

# &#x20;   ports: \["8080:80"]

# ```

# 

# | Alan | Açıklama |

# |---|---|

# | `name` | Lab'ın adı. Docker'daki tüm isimler bununla başlar. |

# | `networks` | Lab içindeki ağlar. |

# | `machines\[].image` | Docker Hub'daki imaj. |

# | `machines\[].networks` | Makinenin bağlı olduğu ağlar. Birden fazla olabilir. |

# | `machines\[].ports` | `"bilgisayar:makine"` port yönlendirmesi. |

# 

# Aynı ağdaki makineler birbirine \*\*adıyla\*\* ulaşabilir (örneğin `ping target`).

# 

# \## Hazır lab'lar

# 

# | Dosya | İçerik |

# |---|---|

# | `labs/web-lab.yaml` | Kali + DVWA. Web zafiyetleri için. DVWA: http://localhost:8080 (`admin` / `password`) |

# | `labs/network-lab.yaml` | DMZ ve iç ağ ayrımı: Kali, iki ağa bağlı nginx ve sadece iç ağdaki Redis. Saldırgan Redis'e doğrudan ulaşamaz. |

# 

# \## Nasıl çalışır?

# 

# ```

# labs/\*.yaml  →  LabLoader (okur + doğrular)  →  LabRunner  →  DockerCli  →  docker

# ```

# 

# \- Oluşturulan her ağa ve makineye `lab=<lab adı>` etiketi konur. `down` ve `reset` sadece bu etiketi taşıyanları siler, bilgisayardaki diğer container'lara dokunmaz.

# \- `reset`, lab'ı silip tariften yeniden kurar. Makinelerde yapılan her değişiklik gider.

# \- `up` tekrar çalıştırılabilir. Zaten var olan ağ ve makineler atlanır.

# 

# \## Geliştirme

# 

# ```

# dotnet run --project src\\Lab.Cli -- up labs\\web-lab.yaml

# dotnet test tests\\Lab.Tests

# ```

# 

# \## Uyarı

# 

# Bu lab'lardaki makineler \*\*bilerek zafiyetli\*\* imajlar içerir. Sadece kendi bilgisayarında, eğitim amaçlı kullan ve internete açma.

# 

# \## Lisans

# 

# MIT

