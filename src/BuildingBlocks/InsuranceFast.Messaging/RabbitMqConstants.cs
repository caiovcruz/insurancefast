namespace InsuranceFast.Messaging
{
    public static class RabbitMqConstants
    {
        public const string Exchange =
            "insurance.exchange";

        public const string ExchangeType =
            "topic";


        public const string PropostaAprovadaQueue =
            "insurance.proposta.aprovada";

        public const string PropostaAprovadaRetryQueue =
            "insurance.proposta.aprovada.retry";

        public const string PropostaAprovadaDlq =
            "insurance.proposta.aprovada.dlq";

        public const string PropostaAprovadaRoutingKey =
            "proposta.aprovada";

        public const string PropostaAprovadaRetryRoutingKey =
            "proposta.aprovada.retry";

        public const string PropostaAprovadaDlqRoutingKey =
            "proposta.aprovada.dlq";


        public const string PropostaRejeitadaQueue =
            "insurance.proposta.rejeitada";

        public const string PropostaRejeitadaRetryQueue =
            "insurance.proposta.rejeitada.retry";

        public const string PropostaRejeitadaDlq =
            "insurance.proposta.rejeitada.dlq";

        public const string PropostaRejeitadaRoutingKey =
            "proposta.rejeitada";

        public const string PropostaRejeitadaRetryRoutingKey =
            "proposta.rejeitada.retry";

        public const string PropostaRejeitadaDlqRoutingKey =
            "proposta.rejeitada.dlq";


        public const string ContratacaoEfetuadaQueue =
            "insurance.contratacao.efetuada";

        public const string ContratacaoEfetuadaRetryQueue =
            "insurance.contratacao.efetuada.retry";

        public const string ContratacaoEfetuadaDlq =
            "insurance.contratacao.efetuada.dlq";

        public const string ContratacaoEfetuadaRoutingKey =
            "contratacao.efetuada";

        public const string ContratacaoEfetuadaRetryRoutingKey =
            "contratacao.efetuada.retry";

        public const string ContratacaoEfetuadaDlqRoutingKey =
            "contratacao.efetuada.dlq";
    }
}
