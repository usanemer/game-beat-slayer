# game-beat-slayer
Unity 엔진으로 개발한 로그라이크 + 리듬게임
기술스택 : Unity 2022, c#
플렛폼 : Mobile
[시연영상](https://drive.google.com/file/d/1EuY9EdSmOihPOyfuRvz11sZd6jEBmFYa/view?usp=drive_link)

##핵심 로직 플로우차트
<img width="2600" height="2014" alt="프레임 진행플로우차트 drawio" src="https://github.com/user-attachments/assets/d44830f0-49f9-4a48-b5cb-fd49b80a72cc" />

##스크립트 설명
###핵심 스크립트 
BattleDirector : 전투 관리자. 전투 로직이 구현된 스크립트

###데이터 구조
PlayerData : 플레이어 데이터
EnemyData : 적 데이터
TimeTable : 노래 및 노트 데이터
Item : 아이템 데이터
Ability : 능력 데이터
Map : 맵 데이터 및 인터페이스

###제어 클래스
PlayerController : 플레이어 데이터 인터페이스
EnemyController : 적 데이터 인터페이스
NoteController : 노트 UI제어 및 노트 데이터 인터페이스
DamageTextController : 데미지 텍스트 UI제어

###기타 씬(Scene)에서 사용되는 스크립트
MainMenuManager
CharacterSettingManager
ChooseAbilityDirector
