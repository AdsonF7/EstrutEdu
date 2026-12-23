# EstrutEdu — Flambagem no Godot

No gerenciador de projetos do Godot 4.3 ou posterior, importe `project.godot` desta pasta e pressione **F5** para executar. O projeto usa GDScript e o renderizador Compatibilidade. Arraste com o botão do meio para orbitar o pilar e use a roda para aproximar ou afastar.

## Exemplo de referência

Selecione **Exemplo A36** para carregar os seguintes parâmetros.

| Parâmetro | Valor |
|---|---:|
| Escala | 1:1 |
| Seção | Circular |
| Diâmetro | 100 mm |
| Comprimento | 3 m |
| Material | Aço A36 |
| Módulo elástico | 200 GPa |
| Vínculos | Articulado–articulado |
| Ampliação visual | 5× |

O exemplo A36 usa E = 200 GPa, L = 3 m e imperfeição inicial L/1000. A carga crítica de Euler é de aproximadamente **1.076.607 N**, a área é de **78,539816 cm²** e a esbeltez é **120**. Sob 500.000 N, a flecha total estimada é 5,601 mm e o encurtamento axial é 0,955 mm. A inércia em mm⁴ usa a conversão de 10¹² no Godot.

## Explorar o laboratório

- **Aplicar carga** aumenta a força até 105% da carga crítica ou até o fim da faixa do material. Clique no gráfico para escolher uma fração da carga crítica. A curva teórica vai até 95% e a linha laranja satura em 100%.
- **Comparar vínculos** mostra os quatro modos normalizados e as cargas relativas. O comprimento efetivo é KL, com K igual a 0,5, 2, 0,7 e 1 na ordem dos botões. A dimensão real é o valor digitado multiplicado pela escala.
- Clique no pilar, na seta ou em um apoio para acessar comprimento, carga ou vínculos. Oculte os apoios para observar a curva completa. A ampliação visual é limitada a 12% de L. A referência reta corresponde à geometria sem imperfeição.
- **Outros ensaios** abre a bancada 3D de tração e compressão axial com as dimensões, material, módulo e força da cena principal. Use o seletor para alternar entre os ensaios. Arraste a barra para girar a câmera, use a roda para zoom e clique duas vezes para restaurar a vista. Os traços marcam o comprimento inicial. A ampliação longitudinal é fixada ao abrir a janela e o desenho limita a variação a 24%. Os números mostram a resposta elástica sem ampliação. A compressão axial considera apenas o encurtamento uniforme. O mesmo menu oferece calculadoras de flexão de uma viga em balanço e torção de barra circular maciça. Confira G na torção, que inicia em 77 GPa. Os cálculos pressupõem comportamento linear elástico e pequenos deslocamentos.
- **Exportar relatório** salva os dados e resultados da flambagem em texto.

O modelo didático de primeira ordem modal usa e = (L/n)/(1 − P/Pcr) e encurtamento PL/(EA). A partir de Pcr, a geometria é ilustrativa. A cor representa a tensão axial média P/A. Os limites últimos vêm do cadastro de materiais do projeto. O aviso de escoamento considera apenas o A36 a 250 MPa. O modelo não calcula plastificação, ruptura, pós-flambagem nem tensão local de flexão.

O galpão vem de `fontes/modelos/CENARIO.blend` e foi exportado como `cenario.glb`, com as texturas de concreto incorporadas. A escala visual do galpão foi ajustada ao enquadramento. Os engastes e as articulações vêm de `fontes/modelos/APOIOS.blend` e estão em `apoios.glb`. O apoio inferior fica sobre o piso, e a seta acompanha o topo do apoio ou do pilar, conforme o vínculo. O pilar e a seta usam geometria gerada na cena. O cache de importação fica em `.godot/` e está no `.gitignore` do projeto.

A pasta `fontes/` guarda modelos editáveis, imagens e diagramas. O arquivo `.gdignore` evita a importação automática desses originais pelo Godot.
