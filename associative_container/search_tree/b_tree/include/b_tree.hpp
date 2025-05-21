#pragma once
#include <functional>
#include <memory>
#include <stack>
#include "search_tree.hpp"

template<typename tkey, typename tvalue>
class b_tree final:
    public search_tree<tkey, tvalue>
{

public:

    class node final
    {
    public:

        typename associative_container<tkey,
            tvalue>::key_value_pair * items; //pair array

        node ** subtrees; //subtrees refs array

        size_t virtual_size; //count values in array (now)

    public:

        explicit node(
            typename associative_container<tkey,
            tvalue>::key_value_pair * items,
            node ** subtrees):
            items(items),
            subtrees(subtrees),
            virtual_size(0)
        {}
    };

private:

    node * _root;
    size_t _elements_count; //summary keys count
    std::stack<std::pair<node**,int>> _stack;

    size_t _degree;
    std::function<bool(tkey const &, tkey const &)> _comparer;


public:

    [[nodiscard]] size_t elements_count() const override
    {
        return _elements_count;
    }

public:

    explicit b_tree(
        size_t t,
        std::function<bool(tkey const &, tkey const &)> comparer = std::less<tkey>());

private:

    void obtain_node(
        tkey const &key);

public:

    void insert(
        tkey const &key,
        tvalue const &value) override;

    void insert(
        tkey const &key,
        tvalue &&value) override;

    void update(
        tkey const &key,
        tvalue const &value) override;

    void update(
        tkey const &key,
        tvalue &&value) override;

    tvalue &obtain(
        tkey const &key) override;

    tvalue dispose(
        tkey const &key) override;

    std::vector<typename associative_container<tkey, tvalue>::key_value_pair> obtain_between(
        tkey const &lower_bound,
        tkey const &upper_bound,
        bool lower_bound_inclusive,
        bool upper_bound_inclusive) override;

public:

    class iterator;

    class iterator_const;

public:

    iterator begin() const;

    iterator end() const;

    iterator_const cbegin() const;

    iterator_const cend() const;

public:

    b_tree(
        b_tree const &other);

    b_tree &operator=(
        b_tree const &other);

    b_tree (
        b_tree && other) noexcept;

    b_tree &operator=(
        b_tree && other) noexcept;

    ~b_tree() noexcept;
};

#include "b_tree.tpp"
