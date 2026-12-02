### 게임 컨셉
- 버려진 우주선에서 깨어난 AI 로봇이 적의 파츠를 뜯어 장착하며 탈출하는 액션 메트로배니아
- 코어 플레이: **적의 공격 능력 탈취** — 쓰러뜨린 적의 파츠를 뜯어내 내 몸에 장착하고, 그 적의 공격을 내 것으로 사용

**원안/컨셉:** 박초림 (Jasper) — 2026-09-27/29 팀원 모집 공지/프로젝트 개요 작성
**개발 기간:** 2026.10.3 – 2027.01.22 · 5인 팀, 약 4개월

### 프로젝트 목표
1. **메트로배니아 스타일의 2D 플랫포머 액션 게임**을 플레이 가능한 프로토타입으로 구현
2. 그레이 박스를 먼저 구현해 **레벨 디자인과 조작감**이 재미있는지를 우선적으로 확인
3. 작은 맵 하나와 보스 한 마리까지의 **스코프**를 포함한 프로토타입 

## How to Play? 
| 키 | 행동 | 설명 |
|---|---|---|
| ← / → | 이동 | 공중에서도 방향 전환 가능 |
| Z | 점프 | 길게 누를수록 높이 뜀 |
| X | 기본 공격 | 바라보는 방향으로 압축 피스톤 타격 |
| S (길게) | 파츠 탈취 | 쓰러진 적 근처에서 눌러 파츠 장착 (이동하면 취소) |
| F | 파츠 사용 | 장착한 파츠로 공격 (사용 횟수 제한) |
| C | 수리 | 제자리에서 체력 회복 |
| ↑ / ↓ (길게) | 둘러보기 | 위/아래 화면 확인 |


## Credits

| 이름 | 역할 | 주요 작업 |
| --- | --- | --- |
| 박초림 | 팀장/개발 | 보스, 적, 파츠/탈취 시스템, 카메라, 레벨 통합(바운드/게이트), Room Tile Filler |
| 박민혁 | 개발 | 플레이어 컨트롤러(이동/점프/공격), 공격/피격, 승강기 시스템, 레벨 구현 |
| 왕다혜 | 개발 | 체력/넉백, UI 시스템, 리스폰, 리페어 시스템, 퍼즐 시스템, 레벨 구현 |
| 라현우 | 기획 | 기획서, 레벨/전투 디자인, 밸런스 디자인, 게임플레이 피드백 |
| 홍은파 | 아트 | 컨셉 아트 스케치, 캐릭터 스프라이트, 타일 스프라이트 |

### 참고
- 이 프로젝트는 **숏트래블 기간** 동안 플레이 가능한 **프로토타입 제작**을 목표로 진행되었습니다.


### Game Concept
- An action metroidvania where an AI robot wakes up on an abandoned spaceship and escapes by ripping parts off enemies and equipping them
- Core gameplay: **Stealing enemy attacks**. Rip a part off a defeated enemy, attach it to your own body, and use that enemy's attack as your own

**Original Idea / Concept:** Chorim Park (Jasper), who wrote the team recruitment post and project overview (Sep 27 & 29, 2026)
**Development Period:** Oct 3, 2026 – Jan 22, 2027 · 5-person team, about 4 months

### Project Goals
1. Build a **metroidvania-style 2D platformer action game** as a playable prototype
2. Build a greybox first, to check early whether the **level design and game feel** are fun
3. Keep the prototype **scope** to one small map and one boss

## How to Play

| Key | Action | Description |
|---|---|---|
| ← / → | Move | You can change direction in midair |
| Z | Jump | Hold longer to jump higher |
| X | Basic Attack | Compressed-piston strike in the direction you're facing |
| S (hold) | Steal Part | Hold near a defeated enemy to equip its part (moving cancels it) |
| F | Use Part | Attack with your equipped part (limited uses) |
| C | Repair | Restore health while standing still |
| ↑ / ↓ (hold) | Look | Look up or down |

## Credits

| Name | Role | Main Work |
| --- | --- | --- |
| Chorim Park | Team Lead / Developer | Boss, enemies, part-stealing system, camera, level integration (bounds/gates), Room Tile Filler |
| Minhyuk Park | Developer | Player controller (movement/jump/attack), attack/hit detection, elevator system, level implementation |
| Dahye Wang | Developer | Health/knockback, UI system, respawn, repair system, puzzle system, level implementation |
| Hyunwoo Ra | Game Designer | Design document, level/combat design, balancing, gameplay feedback |
| Eunpa Hong | Artist | Concept art sketches, character sprites, tile sprites |

### Note
- This project was made during the **Short Travel program**, with the goal of building a **playable prototype**.
