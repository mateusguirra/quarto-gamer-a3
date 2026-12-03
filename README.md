# Quarto Gamer — A3 Computação Gráfica e RV

Projeto da A3 de Computação Gráfica e Realidade Virtual: um quarto gamer em 3D, explorado em primeira pessoa e com objetos interativos.

## Tecnologias

- Unity 6 (6000.6.9f1)
- C#
- Unity Input System

## Funcionalidades

- Controle em primeira pessoa (`FirstPersonController`)
- Interação com objetos do quarto (`PlayerInteractor`, `Interactable`, `ToggleInteractable`)
- Sentar na cadeira (`SeatInteractable`)
- Abrir e fechar a persiana (`BlindsToggle`)
- Sistema de missões com HUD (`QuestManager`, `HUD`)

## Como abrir

1. Clone o repositório:
   ```bash
   git clone https://github.com/mateusguirra/quarto-gamer-a3.git
   ```
2. Abra a pasta no **Unity Hub** (Add → selecione a pasta do projeto) usando o Unity 6000.6.9f1 ou compatível.
3. Abra a cena `Assets/A3/Cenas/QuartoGamer.unity` e clique em **Play**.

## Estrutura

```
Assets/
  A3/Scripts/   scripts do jogo
  A3/Editor/    ferramentas de editor (A3SceneBuilder)
  A3/Cenas/     cena principal (QuartoGamer.unity)
  A3/Modelos/   modelo 3D do quarto (FBX)
  A3/MateriaisGerados/ materiais
Packages/       dependências do projeto
ProjectSettings/ configurações do Unity
```
