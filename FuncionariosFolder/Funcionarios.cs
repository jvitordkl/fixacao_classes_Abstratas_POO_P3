public abstract class Funcionarios
{
    private int _id {  get; set; }
    private string _name { get; set; }
    private string _CPF {  get; set; }
    protected double _salarioBase {  get; set; }
    protected double _adicionalPericulosidade {  get; set; }
    protected double _adicionalInsalubridade {  get; set; }
    protected double _auxilioAlimentacao {  get; set; }

    public Funcionarios()
    {
        _salarioBase = 2500;
        _adicionalInsalubridade = 250;
        _adicionalPericulosidade = 250;
        _auxilioAlimentacao = 250;
    }

    public abstract void AumentoSalarial();
}