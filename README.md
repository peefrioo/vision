# Vision | Windows 11 x64

Clone o repositório em um local permanente. Execute Demo.cmd para simular seis alertas sem acessar contas. A abertura de programas é simulada nesse modo.

## Uso real

Execute Abrir.cmd para comandos locais. Na tela Acessos, marque Abrir ou Alertas e salve. A coluna Destino informa se o programa local foi localizado ou se o Vision vai abrir um site. Escolher .exe permite vincular um executável instalado. Padrão desfaz a escolha. As opções ficam em %LOCALAPPDATA%\VisionDesktop\acessos-v2.txt. O botão Acessos reabre a tela. Calculadora, Bloco de Notas, Paint e Configurações estão sempre disponíveis.
 
Alertas usa o nome da origem informado pelo Windows. Um site pode aparecer só como Edge. Autorizar Edge inclui outras notificações atribuídas a ele. SMS abre o Google Mensagens para pareamento, E-mails abre a composição padrão, Nubank abre o site institucional. O vínculo de executável permite abrir, não autentica contas. Desmarcar alertas interrompe novas coletas daquela origem. Para eliminar registros anteriores use Apagar histórico. O monitor depende da permissão ampla do Windows, filtrada pelo Vision antes de ler o texto. O início automático na bandeja usa escolhas salvas.

 Para o monitor, feche o executável e use Registrar.cmd em um Windows com suporte ao registro de aplicativos de desenvolvimento (pode exigir modo de desenvolvedor). O pacote local é sem assinatura. O script registra o manifesto da pasta App apenas para seu usuário. Abra Vision pelo menu Iniciar, clique Ativar monitor e decida se concede a leitura de notificações. Se o Windows negar, os demais comandos continuam disponíveis. Não mova a pasta registrada. Desinstale pelo menu Iniciar.

Ative notificações nos sites e apps conectados. O Vision consulta a central do Windows a cada 2 segundos enquanto o processo roda, inclusive minimizado. Marque Iniciar com Windows se disponível. Fechar encerra. Pausar interrompe consultas. Suspensão, desligamento, notificações removidas rapidamente, ocultas ou não entregues podem causar lacunas.

## Comandos

- Ctrl + Alt + V ou Vision e Enter exibe um resumo por categoria. Falar resumo usa a voz do sistema.
- Vision abrir calculadora, Vision abrir gmail ou Vision abrir bloco de notas. Aplicativos lista atalhos e endereços cadastrados. O Vision não interpreta comandos de terminal nem executa instruções vindas de mensagens.
- Ativar microfone usa o reconhecedor de fala instalado no Windows, com gramática limitada a Vision e Vision abrir seguido do nome cadastrado. Depende do idioma e microfone. Não há modelo generativo.
- Filtre por origem, texto ou categoria. Clique duas vezes para ler. Selecione uma ou mais linhas e marque como visto para remover o conteúdo local. Não altera o app de origem.

## Dados e limites

Até 1.000 registros locais, incluindo identificadores revisados. O histórico em %LOCALAPPDATA%\VisionDesktop\inbox.bin usa DPAPI do usuário. Outros processos da mesma conta podem acessar os dados. O filtro de códigos de segurança é parcial. A lista pode exibir conteúdo sensível. Para limpar, pause e use Apagar histórico.

Não há conexão direta com contas ou bancos. O app classifica por palavras-chave e pode errar. Não detecta respostas, leitura externa ou confirmação bancária. O navegador pode omitir a origem. A categoria prioritária considera entrevista, proposta, vaga, prazo, reunião, urgente, orçamento, cliente e ETEC.

## Desenvolvimento

Compile com build.ps1 no Windows com .NET Framework 4.8 e Windows SDK 10. O compilador gera App\Vision.exe. Execute Vision.exe /test em pasta gravável para teste sintético. O código de saída 0 indica sucesso. O arquivo test.log registra o tempo local do resumo com lista preenchida e o estado da permissão.

## Para o currículo

Vision — Assistente local para Windows em C# e .NET Framework. Implementei comandos por regras, abertura de aplicativos, classificação de alertas, síntese de voz e histórico criptografado com DPAPI. Criei um modo de demonstração e testes com notificações simuladas.

