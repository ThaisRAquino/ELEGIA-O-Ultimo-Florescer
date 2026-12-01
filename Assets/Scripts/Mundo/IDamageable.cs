// ELEGIA - tudo que a Lâmina de Seiva pode atingir (criaturas, chefes, raízes negras) implementa isto.
public interface IDamageable
{
    // fromDir: 1 se o golpe veio da esquerda para a direita, -1 no sentido contrário
    void TakeHit(int damage, int fromDir);
}
