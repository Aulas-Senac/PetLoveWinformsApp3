using System;

namespace PetLoveWinformsApp3.Data
{
    // 1. A classe do DataSet deve ser partial e estar no nível do namespace
    public partial class petlove_dbDataSet
    {
        // 2. A classe da linha (petsRow) deve estar DENTRO da classe do DataSet, 
        // pois é assim que o Designer a gera.
        public partial class petsRow
        {
            public override string ToString()
            {
                // Agora 'nome' e 'raca' devem aparecer no IntelliSense
                return $"{this.id_pet} - {this.nome} ({this.tipo}) | {this.raca} | {this.idade} {(this.idade == 1 ? "ano" : "anos")}";
            }
        }
    }
}