public interface IEstado
{
    void Entrar(StateMachine mc);
    void Ejecutar(StateMachine mc);
    void Salir(StateMachine mc);
}