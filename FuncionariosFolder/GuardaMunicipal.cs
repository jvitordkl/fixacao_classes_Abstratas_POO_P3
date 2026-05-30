public class GuardaMunicipal : Funcionarios
{
    public GuardaMunicipal():base()
    {

    }
    public override void AumentoSalarial()
    {
        _salarioBase = _salarioBase * 1.1;
        _adicionalPericulosidade = _adicionalPericulosidade * 1.2;
        _auxilioAlimentacao = _auxilioAlimentacao * 1.1;
        _salarioBase = _salarioBase * 1.1;
    }
}