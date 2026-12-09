# HW8 - 2D 企鵝雲朵跳躍遊戲

## 🎮 遊戲介紹
本遊戲使用 Unity 6 製作，玩家需要控制企鵝角色左右移動與跳躍，
透過 10 朵雲朵平台逐步向上移動，最終抵達最高處的紅色終點旗，
完成遊戲挑戰。

## 🕹️ 遊玩方式

| 操作按鍵 | 功能 |
| --- | --- |
| A / ← | 向左移動 |
| D / → | 向右移動 |
| Space | 向上跳躍 |
| 滑鼠左鍵 | 點擊重新開始按鈕 |

- 控制企鵝在不同高度的雲朵平台之間移動。
- 企鵝必須站在雲朵上才能再次跳躍。
- 攝影機與背景會跟隨企鵝上下移動。
- 若不小心掉落至關卡底部，遊戲將自動重新開始。
- 抵達第 10 朵雲並碰到紅色旗子，即可成功過關。
- 過關後顯示 GAME CLEAR，點擊 Tap to Restart 即可重新遊玩。

## 🏆 遊戲機制

| 遊戲事件 | 執行結果 |
| --- | --- |
| 原地站立 | 播放 Idle 動畫 |
| 左右移動 | 播放 Walk 動畫 |
| 向上跳躍 | 播放 Jump 動畫 |
| 掉落至關卡底部 | 自動重新開始 |
| 碰到終點旗 | 進入 GAME CLEAR 畫面 |
| 點擊 Restart | 返回遊戲關卡 |

## 📁 程式架構

| 程式名稱 | 功能 |
| --- | --- |
| PlayerController.cs | 角色移動、跳躍、轉身及動畫切換 |
| CameraController.cs | 攝影機跟隨角色 |
| RespawnController.cs | 掉落偵測及關卡重置 |
| FlagController.cs | 終點旗碰撞偵測及過關判定 |
| ClearDirector.cs | 場景切換及重新開始遊戲 |

## 🗺️ 遊戲場景

| 場景名稱 | 功能 |
| --- | --- |
| SampleScene | 企鵝雲朵跳躍關卡 |
| ClearScene | GAME CLEAR 過關畫面 |

## 🛠️ 開發環境

- Unity 6.3 LTS
- C#
- Universal Render Pipeline (URP)
- Physics 2D
- Animator Controller
- TextMeshPro
