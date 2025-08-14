using NUnit.Framework;

namespace Problems.Tree.NumberOfIslands;
[TestFixture]
public class NumberOfIslandsTest {
    Node _tree1 = new(0) {
        Left = new(1) {
            Left = new(0) {
                Left = new(1) {
                    Left = new(1),
                    Right = new(0)
                },
                Right = new(1) {
                    Left = new(1)
                }
            }
        },
        Right = new(1) {
            Left = new(1)
        }
    };

    Node _tree2 = new(1) {
        Left = new(1) {
            Left = new(0) {
                Left = new(1) {
                    Left = new(1),
                    Right = new(0)
                },
                Right = new(1) {
                    Left = new(1)
                }
            }
        },
        Right = new(1) {
            Left = new(1)
        }
    };

    [Test]
    public void TestTree1() => TestTree(_tree1, 4);

    [Test]
    public void TestTree2() => TestTree(_tree2, 3);

    private void TestTree(Node tree, int result) => Assert.IsTrue(Solution.Solve(tree) == result);
}

