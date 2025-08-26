namespace ExerciseClass
{
    public class Exercise
    {
        public string personName;
        public string exerciseType;
        private int sets;
        private int reps;
        public Exercise()
        {
            personName = "";
            exerciseType = "";
            sets = 0;
            reps = 0;
        }
        public Exercise(string name, string exercise, int s, int r)
        {
            personName = name;
            exerciseType = exercise;
            sets = s;
            reps = r;
        }
        public Exercise(string name, string exercise)
        {
            personName = name;
            exerciseType = exercise;
            sets = 0;
            reps = 0;
        }
        public override string ToString()
        {
            return personName + " does " + reps + " reps of " + sets + " sets of"+ exerciseType;
        }
    }
}
