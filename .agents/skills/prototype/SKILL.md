---
name: prototype
description: "Protótipos descartáveis de UX/lógica para validar Orbit, Workspace, previews e componentes do Pizza sem confundir mockup com produto homologado."
---
# Prototype — Pizza
Adaptada de Matt Pocock, `skills/engineering/prototype`, versão dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf (MIT).

## Pergunta antes do protótipo
Definir uma pergunta que possa ser refutada: ex. Orbit supera navegação linear na primeira conversão? Preview reduz erro sem custo excessivo? O experimento deve comparar alternativas e medir tempo/erros/acessibilidade/custo.

## Protocolo
1. Verificar se há **autorização específica** para produzir arquivos ou executar protótipos. Sem ela, apenas especificação no chat ou esboço.
2. Separar mockup **conceitual** de código de produção; jamais herdar permissões, dados reais, credenciais ou acesso à rede.
3. Prototipar o mínimo, sem persistência, serviços auxiliares nem dependências novas; usar dados sintéticos.
4. Testar alternativa radial, linear e híbrida, teclado, movimento reduzido, contraste e consumo mínimo.
5. Registrar resultados observados, limitações, custo, decisão PCG/PVR e alternativa de descarte.
6. Não incorporar protótipo à main, releases ou interface real sem autorização/aceite independente.

**Previews funcionais:** nunca renderizar HTML/Office/PDF/CAD hostil diretamente no processo privilegiado; isolamento e recursos devem ser demonstrados antes de qualquer implementação.

Origem: `skills/engineering/prototype/SKILL.md`; licença em `../MATT-POCOCK-LICENSE.md`.
