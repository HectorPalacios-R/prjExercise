using ExerciseClass;

namespace TestExercise
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Exercise exercise1 = new Exercise("Hector", "Bench Press", 7, 4);
            Assert.AreEqual("Hector does 4 reps of 7 sets of Bench Press", exercise1.ToString());

        }
    }
}
