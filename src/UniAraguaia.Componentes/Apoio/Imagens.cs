namespace UniAraguaia.Componentes.Apoio;

/// <summary>
/// As imagens fixas do site, num lugar só. Para trocar uma: ponha o arquivo novo em
/// src/UniAraguaia.Publicacao/wwwroot/img e mude o caminho aqui (ou use o mesmo nome do arquivo antigo).
/// O tamanho anotado é o da imagem atual; mantenha a mesma proporção (detalhes no README, seção "Imagens").
/// </summary>
public static class Imagens
{
    /// <summary>Logo colorido do topo. Fundo transparente, mais ou menos 5,5 de largura para 1 de altura. Tamanho atual: 440 × 80 px.</summary>
    public const string LogoColorido = "img/marca/logo-colorido.webp";

    /// <summary>Logo branco, só no rodapé. Fundo transparente, mesma proporção do colorido. Tamanho atual: 440 × 81 px.</summary>
    public const string LogoBranco = "img/marca/logo-branco.webp";

    /// <summary>Medalha do conceito 5 do MEC. Fundo transparente. Tamanho atual: 260 × 238 px.</summary>
    public const string SeloMec = "img/marca/selo-conceito-5-mec.webp";

    /// <summary>Cartão do e-MEC no fim da página inicial. Tamanho atual: 278 × 374 px.</summary>
    public const string EmecCartao = "img/marca/emec-cartao.png";

    /// <summary>QR Code do e-MEC no rodapé. Quadrado. Tamanho atual: 184 × 184 px.</summary>
    public const string EmecQr = "img/marca/emec-qr.png";

    /// <summary>Selo Google for Education no rodapé. Tamanho atual: 220 × 129 px.</summary>
    public const string GoogleForEducation = "img/marca/google-for-education.webp";

    /// <summary>Foto aérea do letreiro, na capa da página inicial. O site preenche um quadro largo e pode cortar as bordas: deixe o letreiro no centro. Tamanho atual: 1300 × 914 px.</summary>
    public const string FotoDeCapa = "img/fotos/capa-letreiro.webp";

    /// <summary>Fachada na Avenida T-10, na seção sobre a UniAraguaia. Foto em pé; o site pode cortar as bordas: deixe o prédio no centro. Tamanho atual: 800 × 979 px.</summary>
    public const string FotoDaFachada = "img/fotos/fachada-avenida-t10.webp";
}
