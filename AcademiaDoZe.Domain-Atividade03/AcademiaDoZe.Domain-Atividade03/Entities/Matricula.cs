// Iago Barboza
using AcademiaDoZe.Domain.Common;
using AcademiaDoZe.Domain.Enums;
using AcademiaDoZe.Domain.Services;
using AcademiaDoZe.Domain.ValueObjects;

namespace AcademiaDoZe.Domain.Entities;

public class Matricula : Entity
{
    public Aluno AlunoMatricula { get; private set; }
    public MatriculaPlano Plano { get; private set; }
    public DateOnly DataInicio { get; private set; }
    public DateOnly DataFim { get; private set; }
    public string Objetivo { get; private set; }
    public MatriculaRestricoes RestricoesMedicas { get; private set; }
    public string ObservacoesRestricoes { get; private set; }
    public Arquivo? LaudoMedico { get; private set; }

    private Matricula(
        int id,
        Aluno alunoMatricula,
        MatriculaPlano plano,
        DateOnly dataInicio,
        DateOnly dataFim,
        string objetivo,
        MatriculaRestricoes restricoesMedicas,
        Arquivo? laudoMedico,
        string observacoesRestricoes = "") : base(id)
    {
        AlunoMatricula = alunoMatricula;
        Plano = plano;
        DataInicio = dataInicio;
        DataFim = dataFim;
        Objetivo = objetivo;
        RestricoesMedicas = restricoesMedicas;
        LaudoMedico = laudoMedico;
        ObservacoesRestricoes = observacoesRestricoes;
    }

    public static Result<Matricula> Criar(
        int id,
        Aluno alunoMatricula,
        MatriculaPlano plano,
        DateOnly dataInicio,
        DateOnly dataFim,
        string objetivo,
        MatriculaRestricoes restricoesMedicas,
        Arquivo? laudoMedico,
        string observacoesRestricoes = "")
    {
        var notifications = new List<Notification>();

        if (alunoMatricula == null)
            notifications.Add(new Notification("AlunoMatricula", "ALUNO_OBRIGATORIO"));

        if (!Enum.IsDefined(plano))
            notifications.Add(new Notification("Plano", "PLANO_INVALIDO"));

        if (dataInicio == default)
            notifications.Add(new Notification("DataInicio", "DATA_INICIO_OBRIGATORIA"));

        if (dataFim == default)
            notifications.Add(new Notification("DataFim", "DATA_FIM_OBRIGATORIA"));
        else if (dataInicio != default && dataFim < dataInicio)
            notifications.Add(new Notification("DataFim", "DATA_FIM_ANTERIOR_INICIO"));

        if (NormalizadoService.TextoVazioOuNulo(objetivo))
            notifications.Add(new Notification("Objetivo", "OBJETIVO_OBRIGATORIO"));
        else
            objetivo = NormalizadoService.LimparEspacos(objetivo);

        observacoesRestricoes = NormalizadoService.LimparEspacos(observacoesRestricoes);

        var valorRestricoes = (int)restricoesMedicas;
        const int todasRestricoesValidas =
            (int)MatriculaRestricoes.Diabetes |
            (int)MatriculaRestricoes.PressaoAlta |
            (int)MatriculaRestricoes.Labirintite |
            (int)MatriculaRestricoes.Alergias |
            (int)MatriculaRestricoes.ProblemasRespiratorios |
            (int)MatriculaRestricoes.RemedioContinuo;

        if ((valorRestricoes & ~todasRestricoesValidas) != 0)
            notifications.Add(new Notification("RestricoesMedicas", "RESTRICOES_INVALIDAS"));

        if (alunoMatricula != null)
        {
            var hoje = DateOnly.FromDateTime(DateTime.Today);
            var idade = hoje.Year - alunoMatricula.DataNascimento.Year;
            if (alunoMatricula.DataNascimento > hoje.AddYears(-idade))
                idade--;

            if (idade >= 12 && idade <= 16 && laudoMedico == null)
                notifications.Add(new Notification("LaudoMedico", "LAUDO_MEDICO_IDADE_OBRIGATORIO"));

            if (restricoesMedicas != MatriculaRestricoes.None && laudoMedico == null)
                notifications.Add(new Notification("LaudoMedico", "LAUDO_MEDICO_RESTRICOES_OBRIGATORIO"));
        }

        if (notifications.Count != 0)
            return Result<Matricula>.Failure(notifications);

        return Result<Matricula>.Success(new Matricula(
            id,
            alunoMatricula,
            plano,
            dataInicio,
            dataFim,
            objetivo,
            restricoesMedicas,
            laudoMedico,
            observacoesRestricoes));
    }
}
