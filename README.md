# Quarto Gamer — A3 Computação Gráfica e Realidade Virtual

Ambiente virtual imersivo em primeira pessoa: um quarto gamer modelado no **Blender** e montado e programado no **Unity**. O jogador começa com o quarto escuro e, a cada interação, o quarto "ganha vida".

**UNIFACS · Computação Gráfica e Realidade Virtual · Avaliação A3**

![Mesa gamer com três monitores ligados](Docs/imagens/mesa.jpg)

![Visão geral do quarto](Docs/imagens/quarto.jpg)

## Equipe

| Integrante | Participação |
| --- | --- |
| [Nome 1] | [o que fez] |
| [Nome 2] | [o que fez] |
| [Nome 3] | [o que fez] |
| [Nome 4] | [o que fez] |
| [Nome 5] | [o que fez] |

## Interações

Todas usam a tecla **E**, mirando no objeto:

| Interação | Onde |
| --- | --- |
| Acender / apagar a luz | Interruptor ao lado da porta |
| Ligar / desligar o LED | Controle branco em cima da mesa |
| Ligar / desligar o computador | Monitores |
| Sentar na cadeira gamer | Cadeira |
| Sentar no pufe | Pufe |
| Abrir / fechar a persiana | Janela |

**Controles:** WASD anda · mouse olha · Shift corre · Espaço pula ou levanta · E interage · Tab mostra os objetivos · Esc pausa.

## Como abrir

**Requisitos:** Unity 6 com URP (Universal Render Pipeline) e Blender 5.x.

1. Clone o repositório ou baixe o ZIP (botão verde **Code → Download ZIP**).
2. No **Unity Hub**, clique em **Add → Add project from disk** e escolha a pasta do projeto.
3. Abra a cena `Assets/A3/Cenas/QuartoGamer.unity` e aperte **Play**.
   - Se a cena não existir, use o menu **A3 → Montar cena do Quarto Gamer**.

Para jogar sem o Unity, baixe o executável para Windows na aba **Releases**.

## Estrutura do repositório

```
Assets/A3/
├── Modelos/QuartoGamer.fbx     modelo exportado do Blender
├── Texturas/                   10 texturas criadas pela equipe
├── Scripts/                    9 scripts C# do jogo
├── Editor/A3SceneBuilder.cs    monta a cena automaticamente (menu A3)
└── Cenas/QuartoGamer.unity     cena principal
Blender/a3_quarto_gamer.blend    projeto do Blender (fonte do modelo)
Docs/imagens/                    imagens do README
```

## Scripts C#

| Script | Função |
| --- | --- |
| `FirstPersonController` | Andar, olhar, correr, pular, sentar e levantar |
| `PlayerInteractor` | Raio (raycast) do centro da tela, alcance de 2,6 m; executa a ação com E |
| `Interactable` | Classe abstrata: todo objeto interativo tem um texto e uma ação |
| `ToggleInteractable` | Liga/desliga trocando o material e acendendo luzes (luz, LED, computador) |
| `SeatInteractable` | Sentar (cadeira e pufe) |
| `BlindsToggle` | Gira as lâminas da persiana |
| `QuestManager` | Lista de objetivos |
| `HUD` | Mira, texto "[E] ação", objetivos e tela inicial |
| `InputCompat` | Lê teclado e mouse no Input System novo e no antigo |
| `A3SceneBuilder` | Script de editor que monta a cena a partir do FBX |

## Dados técnicos

| Item | Valor |
| --- | --- |
| Métrica | Sistema métrico: 1 unidade = 1 m (Blender e Unity) |
| Fator de escala do modelo-base | 0,75 m ÷ 1,12 ≈ 0,67 |
| Dimensões do quarto | 3,015 × 3,015 m, pé-direito de 3 m |
| Área / perímetro / volume | ≈ 9,09 m² / ≈ 12,06 m / ≈ 27,4 m³ |
| Objetos no Blender | 221 (191 malhas + 30 vazios) |
| Malhas criadas pela equipe | 34 |
| Vértices / faces | 9.264 / 8.956 (≈ 15,4 mil triângulos) |
| Materiais / texturas | 45 / 10 |
| Luzes no Unity | 5 (sol, teto, monitores, LED, neon) |
| Renderização | URP, em tempo real |

## Ferramentas

- **Blender:** modelagem, organização em coleções, escala, materiais PBR, mapeamento UV e exportação FBX.
- **Unity:** importação com colisores, jogador em primeira pessoa, iluminação em tempo real, interações em C# e interface.

## Créditos

- Os móveis da base (mesa, cadeira, monitores, persiana, prateleira, lixeira) vêm do modelo de terceiros **"Low Poly Gaming Room"**. No Blender, eles ficam na coleção `Base_QuartoGamer`.
- Paredes, teto, porta, pufe, controle, letreiro neon, fitas de LED, interruptor, luminária, texturas e toda a programação foram feitos para este projeto (coleção `A3_Criados_Equipe`).
