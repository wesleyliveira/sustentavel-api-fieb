import requests
import pandas as pd
import urllib3

# Desabilita avisos de certificado local (importante para o localhost)
urllib3.disable_warnings(urllib3.exceptions.InsecureRequestWarning)

# A URL da sua API que está rodando no terminal (confira a porta no seu dotnet run)
URL_API = "https://localhost:7264/api/Sustentabilidade"

def extrair_dados():
    try:
        print(f"conectando em {URL_API}...")
        # O Python faz um GET na sua API C#
        response = requests.get(URL_API, verify=False)

        if response.status_code == 200:
            dados = response.json()

            # Criando o DataFrame (tabela do Python)
            df = pd.DataFrame(dados)

            # Gerando o arquivo Excel
            nome_arquivo = "Relatorio_Sustentabilidade_FIEB.xlsx"
            df.to_excel(nome_arquivo, index=False)

            print(f"Sucesso! Relatório Gerado: {nome_arquivo}")
            print("\nResumo dos Dados Encontrados:")
            print(df[['nomeEmpresa', 'economiaGerada']])
        else:
            print(f"Erro na API: Status {response.status_code}")

    except Exception as e:
        print(f"Erro Conexão: {e}")

if __name__ == "__main__":
    extrair_dados()

        