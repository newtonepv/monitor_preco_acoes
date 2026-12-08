

## Descrição

Programa de terminal que monitora o preço de uma ação negociada na bolsa da B3 e envia um e-mail de alerta quando o preço sai dos limites definidos pelo usuário. Também consegue só consultar dados de uma ação para facilitar a definição de limites.

## Requisitos

- **.NET 10 SDK**

## Configurações

As configurações são definidas no arquivo config.json:

```json
{
  "HostEmail": "seu.email@gmail.com",
  "HostAppPassword": "senha-de-app-do-google",
  "Recipient": "quem.recebe.o.alerta@exemplo.com",
  "StockPricesAPIKey": "seu-token-da-brapi",
  "BrokerURL": "https://sua-corretora.com.br/",
  "TimeoutMinutes": 5
}
```

| Campo | Para que serve |
|---|---|
| `HostEmail` | Endereço Gmail que envia o alerta. |
| `HostAppPassword` | Senha de app do Google, para obter a senha é preciso ativar a verificação de 2 etapas e criar uma senha de app em https://myaccount.google.com/apppasswords. |
| `Recipient` | Endereço Gmail que recebe o alerta. |
| `StockPricesAPIKey` | Chave API da brapi.dev, usado para consultar o valor das cotações, a api é gratis, apenas precisa criar conta.|
| `BrokerURL` | Link enviadoo no e-mail para facilitar o acesso à sua corretora, home broker, o link pode ser o que você quiser. |
| `TimeoutMinutes` | Número inteiro de minutos de espera depois de um alerta antes de verificar de novo. |
| `SmtpHost` / `SmtpPort` | Servidor e porta SMTP (padrão: `smtp.gmail.com` e `587`). |


## Como usar

```
cd monitor/
```

**Consultar os dados de uma ação**

Linux:
```
./monitor PETR4
```

Windows:
```
.\monitor.exe PETR4
```

**Monitorar uma ação**

Linux:
```
./monitor PETR4 42.88 40.10
```

Windows:
```
.\monitor.exe PETR4 42.88 40.10
```

Os argumentos são:
1. o ticker da ação;
2. o limite superior.
3. o limite inferior.

**Os números dos limites devem usar ponto como separador decimal.**

## Como rodar

1. entre na pasta `monitor/`:

```
cd monitor/
```

2. configure o `config.json` .

3. Dê permissão de execução:

Linux:
```
chmod +x monitor
```

Windows: não é necessário.

4. Execute:

Linux:
```
./monitor PETR4
./monitor PETR4 42.88 40.10
```

Windows:
```
.\monitor.exe PETR4
.\monitor.exe PETR4 42.88 40.10
```

## Uso de IA
Eu utilizei a IA apenas para pesquisas que fossem durar muito tempo para achar em documentações ou no stack overflow, listei essas perguntas aqui:

- diferença entre IObservable e IAsyncEnumerable.
- como criar uma distribuição normal em c#.
- como importar o pacote que tem Observable.
- melhores APIs para consultar cotação de ações na bolsa da B3.
- Onde ficam registradas as dependencias em projetos .NET.
- em qual namespace está o CancelToken.
- como declarar um delegado com parâmetros como parametro de uma função.
- utiliadade do ".ObserveOn" ao usar o .Observe.
- quais bibliotecas usar para enviar emails.
- porque usar a porta 587.
- como gerar um executavel a partir de um projeto c#.
- como transformar a resposta da API de json para uma classe.
- como resolver alguns problemas de extensão do vs code.
- string vs String, float vs Float.
- liste diferentes SmtpHosts smtp.

O resto eu peguei por documentações ou as vezes a IA do google já respondia quando eu pesquisava.

## Justificativa da arquitetura adotada
Eu utilizei essa arquitetura (em camadas) porque acho que ela escala bem para este caso, por exemplo, no caso da interface de API permite trocar dentre a api mock e a api normal sem mudar muito no código, depois, se precisar fazer testes, facilita os testes unitários.
Aprendi este padrão quando trabalhava no banco btg pactual. Entendo que talvez não seja necessária a API do repositório por agora, mas se o programa for escalar e precisarem ser feitos testes, vai facilitar colocar eles no código pois só vai precisar mudar uma linha nos  useCase que chamam ele. 
